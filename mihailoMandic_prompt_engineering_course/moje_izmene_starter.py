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

# Starter Prompts
summarization = """
Summarize this text:

The Eiffel Tower is a wrought-iron tower in Paris, France. It was completed
in 1889 for the World's Fair and has become one of the most recognized
landmarks in the world. Millions of tourists visit the tower every year.
"""

classification = """
Classify this review:

I bought this laptop last month and it has been fantastic. The battery lasts
all day, performance is excellent, and the screen looks amazing.
"""

extraction = """
Extract data from this:

John Smith works for Contoso Ltd. He can be reached at
john.smith@contoso.com or 555-123-4567. He is based in Seattle.
"""

rag = """
Tell me about a topic:

Artificial Intelligence
"""

response = client.chat.completions.create(
    model="gpt-5",
    messages=[{"role": "user", "content": summarization}]
)

print("=== Starter Prompt Output ===")
print(response.choices[0].message.content)