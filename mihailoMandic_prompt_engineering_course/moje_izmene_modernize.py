"""
Prompt Engineering for Improved Performance
All examples use Python and the OpenAI client.

Prereqs:
  pip install openai
  pip install python-dotenv
  export API_KEY = os.environ[...]
"""
import os
from openai import OpenAI
from dotenv import load_dotenv, find_dotenv

# read local .env file
_ = load_dotenv(find_dotenv())

# ---- Configuration ----
# Generate an OpenAI API Key at https://platform.openai.com/api-keys
key = os.environ['OPENAI_API_KEY']
if not key:
    raise SystemExit("Error: Missing API key. Set OPENAI_API_KEY.")

# ---- Client ----
client = OpenAI(
    api_key=key
)

# ---------------------------------------------------------------------------
# CLIP (Modernizing a Legacy Prompt)
# ---------------------------------------------------------------------------

# Legacy Prompt
legacy_prompt = """
Extract data from this:

John Smith works for Contoso Ltd. He can be reached at
john.smith@contoso.com or 555-123-4567. He is based in Seattle.
"""

legacy_response = client.chat.completions.create(
    model="gpt-5",
    messages=[{"role": "user", "content": legacy_prompt}]
)

print("=== Legacy Prompt Output ===")
print(legacy_response.choices[0].message.content)

# Modernized Prompt with structured output
modern_prompt = """
You are a data extraction assistant.

Your task is to extract structured contact information from the text below.

Extract only information that is explicitly provided.
Do not infer, assume, or generate missing values.

Return a JSON object using this schema:

{
  "name": "",
  "company": "",
  "email": "",
  "phone": "",
  "location": ""
}

Text:

John Smith works for Contoso Ltd. He can be reached at
john.smith@contoso.com or 555-123-4567. He is based in Seattle.
"""

modern_response = client.chat.completions.create(
    model="gpt-5",
    messages=[{"role": "user", "content": modern_prompt}],
    response_format={"type": "json_object"}
)

print("\n=== Modernized Prompt Output ===")
print(modern_response.choices[0].message.content)