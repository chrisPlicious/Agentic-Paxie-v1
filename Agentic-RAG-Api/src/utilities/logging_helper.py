from langchain_core.messages import HumanMessage, AIMessage, ToolMessage
import tiktoken
def calculate_total_tokens(messages):
    total_input = 0
    total_output = 0
    total_toolcalls = 0
    
    for msg in messages:
        # Check if the message is an AIMessage (where token usage is stored)
        if isinstance(msg, AIMessage):
            # 1. Extract from standard usage_metadata (recommended)
            if hasattr(msg, 'usage_metadata') and msg.usage_metadata:
                total_input += msg.usage_metadata.get('input_tokens', 0)
                total_output += msg.usage_metadata.get('output_tokens', 0)
            
            # 2. Backup: Check in response_metadata (provider specific)
            elif 'usage' in msg.response_metadata:
                usage = msg.response_metadata['usage']
                total_input += usage.get('input_tokens', 0)
                total_output += usage.get('output_tokens', 0)

    
        if isinstance(msg, ToolMessage):
            total_toolcalls += 1
        # 3. Handle custom string logging (like your 'InputToken=50' example)
        # Some custom wrappers put usage in the content string itself
        if isinstance(msg, dict) and 'content' in msg:  
            content = msg['content']
            if "InputToken=" in content and "OutputToken=" in content:
                try:
                    parts = content.split(' ')
                    in_val = int(parts[-2].split('=')[1])
                    out_val = int(parts[-1].split('=')[1])
                    total_input += in_val
                    total_output += out_val
                except (IndexError, ValueError):
                    pass
    return (total_input, total_output, total_toolcalls)

def calculate_text_token(text: str) :
    try :
        encoding = tiktoken.get_encoding('cl100k_base')
        return len(encoding.encode(text=text))
    except:
        print('calculation of text token failed...')
        return 0