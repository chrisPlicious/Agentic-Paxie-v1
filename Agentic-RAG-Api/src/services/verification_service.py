import re
from pydantic import BaseModel
from langchain_core.messages import HumanMessage
from src.model.credentials import AuthAICredentials
from src.factory.ProviderFactory import AIProviderFactory

# Documents scoring at or above this threshold are accepted into the vector DB.
_PASS_THRESHOLD = 0.6

# How many questions the LLM generates per document.
_QUESTION_COUNT = 3


class VerificationResult(BaseModel):
    passed: bool
    score: float
    reason: str


class VerificationService:
    """
    LLM-based document quality verifier.

    Generates content-specific questions from the extracted text, asks the LLM
    to answer them using only the document, then scores answer quality to
    decide pass/fail.
    """

    def __init__(self, credentials: AuthAICredentials):
        provider = AIProviderFactory.create_llm(credentials)
        self.llm = provider.get_llm()

    async def verify(self, text: str, filename: str) -> VerificationResult:
        """
        Runs three-prompt verification pipeline on extracted document text.

        Args:
            text:     Full extracted text of the document.
            filename: Original file name (used in prompts for context).

        Returns:
            VerificationResult with passed, score (0.0–1.0), and reason.
        """
        try:
            # Guard: empty document always fails
            if not text or len(text.strip()) < 100:
                return VerificationResult(
                    passed=False,
                    score=0.0,
                    reason="Document text is empty or too short to verify.",
                )

            sample = text[:4000]  # limit context sent to LLM

            # --- Prompt 1: generate questions ---
            q_prompt = (
                f"You are a document quality assessor.\n\n"
                f"Read the following excerpt from the document '{filename}' and generate "
                f"exactly {_QUESTION_COUNT} specific, answerable questions whose answers "
                f"are clearly present in the text. Output ONLY the numbered questions, "
                f"one per line, with no extra commentary.\n\n"
                f"Document excerpt:\n{sample}"
            )
            q_response = await self.llm.ainvoke([HumanMessage(content=q_prompt)])
            questions_text = q_response.content.strip()

            # --- Prompt 2: answer questions from document ---
            a_prompt = (
                f"Answer each question below using ONLY the information in the document "
                f"excerpt provided. If the document does not contain enough information "
                f"to answer a question, respond 'Not found'.\n\n"
                f"Document excerpt:\n{sample}\n\n"
                f"Questions:\n{questions_text}"
            )
            a_response = await self.llm.ainvoke([HumanMessage(content=a_prompt)])
            answers_text = a_response.content.strip()

            # --- Prompt 3: score answer quality ---
            s_prompt = (
                f"You are evaluating whether a document was correctly extracted and "
                f"converted. Below are questions generated from the document and the "
                f"LLM's answers based solely on the document text.\n\n"
                f"Questions:\n{questions_text}\n\n"
                f"Answers:\n{answers_text}\n\n"
                f"Rate the overall quality of the answers on a scale from 0.0 to 1.0, "
                f"where 1.0 means all questions were answered accurately and 0.0 means "
                f"none could be answered. Reply with ONLY a decimal number between 0.0 "
                f"and 1.0, e.g. '0.75'."
            )
            s_response = await self.llm.ainvoke([HumanMessage(content=s_prompt)])
            score_text = s_response.content.strip()

            score = _parse_score(score_text)
            passed = score >= _PASS_THRESHOLD
            reason = (
                f"LLM verification score: {score:.2f} "
                f"({'pass' if passed else 'fail'}, threshold {_PASS_THRESHOLD}). "
                f"Questions: {questions_text[:200]}"
            )

            return VerificationResult(passed=passed, score=score, reason=reason)

        except Exception as e:
            print(f"VerificationService error for '{filename}': {e}")
            return VerificationResult(
                passed=False,
                score=0.0,
                reason=f"Verification failed due to error: {type(e).__name__}: {e}",
            )


def _parse_score(raw: str) -> float:
    """Extract the first decimal number from the LLM score response."""
    match = re.search(r"-?(?:[01](?:\.\d+)?|\.\d+)", raw)
    if match:
        value = float(match.group(0))
        return max(0.0, min(1.0, value))
    return 0.0
