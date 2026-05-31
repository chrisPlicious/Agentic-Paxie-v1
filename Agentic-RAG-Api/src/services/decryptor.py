import base64
from Crypto.PublicKey import RSA
from Crypto.Cipher import PKCS1_OAEP
from Crypto.Hash import SHA256

class RSAService:
    def __init__(self, key):           
        raw_key = base64.b64decode(key)
        rsa_key = RSA.import_key(raw_key)
        self.cipher_func = PKCS1_OAEP.new(rsa_key, hashAlgo=SHA256)   


