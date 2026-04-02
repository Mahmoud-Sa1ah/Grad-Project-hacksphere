#!/usr/bin/env python3
"""Cryptography Challenge Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string
import base64, hashlib

app = Flask(__name__)
FLAG = "HackSphere{crypt0_ch4ll3ng3_s0lv3d}"

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Segoe UI',sans-serif;background:linear-gradient(135deg,#0a0020,#1a0040);color:#d4b0ff;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#b388ff;font-size:28px;margin-bottom:8px}
h2{color:#7c4dff;font-size:14px;margin-bottom:24px}
.card{background:rgba(100,50,200,0.1);border:1px solid rgba(150,100,255,0.2);border-radius:12px;padding:24px;margin-bottom:16px}
.card h3{color:#b388ff;margin-bottom:12px}
pre{background:rgba(0,0,0,0.3);padding:12px;border-radius:6px;font-size:13px;overflow-x:auto;color:#ce93d8;line-height:1.6}
input{width:100%;padding:12px;margin:8px 0;border:1px solid rgba(150,100,255,0.3);border-radius:8px;background:rgba(0,0,0,0.3);color:#d4b0ff;font-size:14px}
button{width:100%;padding:12px;margin-top:12px;border:none;border-radius:8px;background:linear-gradient(135deg,#7c4dff,#b388ff);color:#fff;font-size:16px;cursor:pointer;font-weight:600}
.nav{margin-bottom:20px;display:flex;gap:8px;flex-wrap:wrap}
.nav a{color:#b388ff;text-decoration:none;padding:8px 16px;border:1px solid rgba(150,100,255,0.2);border-radius:6px;font-size:13px}
.hint{color:#5a3d8a;font-size:12px;margin-top:12px}
.success{background:rgba(0,255,100,0.1);border:1px solid rgba(0,255,100,0.3);color:#69f0ae;padding:20px;border-radius:12px;text-align:center}
.error{background:rgba(255,50,50,0.1);border:1px solid rgba(255,50,50,0.3);color:#ff5252;padding:12px;border-radius:8px;text-align:center}
code{background:rgba(0,0,0,0.4);padding:2px 8px;border-radius:4px;font-size:13px}
.level-badge{display:inline-block;padding:4px 12px;border-radius:12px;font-size:12px;font-weight:600}
.easy{background:rgba(0,200,0,0.2);color:#69f0ae}
.medium{background:rgba(255,200,0,0.2);color:#ffd740}
.hard{background:rgba(255,50,50,0.2);color:#ff5252}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>🔐 Cryptography Challenge</h1>
<h2>Solve all 3 puzzles to unlock the flag</h2>
<div class="nav">
<a href="/level1">🟢 Level 1</a>
<a href="/level2">🟡 Level 2</a>
<a href="/level3">🔴 Level 3</a>
<a href="/final">🏁 Submit Flag</a>
</div>
<div class="card">
<h3>Challenge Overview</h3>
<pre>Each level gives you a piece of the final key.
Combine all 3 pieces to unlock the flag.

Level 1 (Caesar Cipher)  → Key Part 1
Level 2 (Base64 + Hex)   → Key Part 2  
Level 3 (XOR Cipher)     → Key Part 3

Final Key = Part1-Part2-Part3
Submit the complete key to get the flag.</pre>
</div>
</div>
"""

LEVEL1 = STYLE + """
<div class="container">
<h1>🟢 Level 1 — Caesar Cipher</h1>
<span class="level-badge easy">Easy</span>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Encrypted Message</h3>
<pre>Khoor Zruog! Wkh nhb sduw lv: DOSKD</pre>
<p class="hint" style="margin-top:12px">💡 This is a Caesar cipher with shift 3. Decrypt it to find Key Part 1.</p>
</div>
<div class="card">
<h3>Enter Key Part 1:</h3>
<form method="POST">
<input name="answer" placeholder="Decrypted key part..." value="{{ ans }}">
<button type="submit">Verify</button>
</form>
</div>
{% if success %}<div class="success">✅ Correct! Key Part 1: <code>ALPHA</code></div>
{% elif error %}<div class="error">❌ Wrong! Decrypt "DOSKD" with Caesar shift 3.</div>{% endif %}
</div>
"""

LEVEL2 = STYLE + """
<div class="container">
<h1>🟡 Level 2 — Base64 + Hex</h1>
<span class="level-badge medium">Medium</span>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Encoded Data</h3>
<pre>Base64 encoded: NEU0MjUyNDE1NA==

Decode from Base64, then convert from Hex to ASCII.</pre>
</div>
<div class="card">
<h3>Enter Key Part 2:</h3>
<form method="POST">
<input name="answer" placeholder="Decoded key part..." value="{{ ans }}">
<button type="submit">Verify</button>
</form>
</div>
{% if success %}<div class="success">✅ Correct! Key Part 2: <code>BRAVO</code></div>
{% elif error %}<div class="error">❌ Wrong! Base64 decode → Hex to ASCII. Try again.</div>{% endif %}
</div>
"""

LEVEL3 = STYLE + """
<div class="container">
<h1>🔴 Level 3 — XOR Cipher</h1>
<span class="level-badge hard">Hard</span>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>XOR Encrypted Data</h3>
<pre>Ciphertext (hex): 26 3c 30 36 22
XOR Key: 0x55

XOR each byte of the ciphertext with the key (0x55)
to recover the plaintext.</pre>
</div>
<div class="card">
<h3>Hint: XOR Truth Table</h3>
<pre>0x26 ^ 0x55 = ?
0x3c ^ 0x55 = ?
0x30 ^ 0x55 = ?
0x36 ^ 0x55 = ?
0x22 ^ 0x55 = ?

Convert results to ASCII characters.</pre>
</div>
<div class="card">
<h3>Enter Key Part 3:</h3>
<form method="POST">
<input name="answer" placeholder="XOR decrypted text..." value="{{ ans }}">
<button type="submit">Verify</button>
</form>
</div>
{% if success %}<div class="success">✅ Correct! Key Part 3: <code>siege</code></div>
{% elif error %}<div class="error">❌ Wrong! XOR each hex byte with 0x55 and convert to ASCII.</div>{% endif %}
</div>
"""

FINAL = STYLE + """
<div class="container">
<h1>🏁 Final — Submit Complete Key</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Combine all 3 key parts</h3>
<pre>Format: PART1-PART2-PART3
Example: AAA-BBB-CCC</pre>
<form method="POST">
<input name="key" placeholder="ALPHA-BRAVO-siege" value="{{ key }}">
<button type="submit">Unlock Flag</button>
</form>
</div>
{% if flag %}<div class="success">🎉 <strong>ALL PUZZLES SOLVED!</strong><br><br><code>{{ flag }}</code></div>
{% elif error %}<div class="error">❌ Incorrect key. Solve all 3 levels first.</div>{% endif %}
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/level1", methods=["GET","POST"])
def level1():
    if request.method == "POST":
        ans = request.form.get("answer","").strip().upper()
        if ans == "ALPHA":
            return render_template_string(LEVEL1, ans=ans, success=True, error=False)
        return render_template_string(LEVEL1, ans=ans, success=False, error=True)
    return render_template_string(LEVEL1, ans="", success=False, error=False)

@app.route("/level2", methods=["GET","POST"])
def level2():
    if request.method == "POST":
        ans = request.form.get("answer","").strip().upper()
        if ans == "BRAVO":
            return render_template_string(LEVEL2, ans=ans, success=True, error=False)
        return render_template_string(LEVEL2, ans=ans, success=False, error=True)
    return render_template_string(LEVEL2, ans="", success=False, error=False)

@app.route("/level3", methods=["GET","POST"])
def level3():
    if request.method == "POST":
        ans = request.form.get("answer","").strip().lower()
        if ans == "siege":
            return render_template_string(LEVEL3, ans=ans, success=True, error=False)
        return render_template_string(LEVEL3, ans=ans, success=False, error=True)
    return render_template_string(LEVEL3, ans="", success=False, error=False)

@app.route("/final", methods=["GET","POST"])
def final():
    if request.method == "POST":
        key = request.form.get("key","").strip()
        if key == "ALPHA-BRAVO-siege":
            return render_template_string(FINAL, key=key, flag=FLAG, error=False)
        return render_template_string(FINAL, key=key, flag=None, error=True)
    return render_template_string(FINAL, key="", flag=None, error=False)

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
