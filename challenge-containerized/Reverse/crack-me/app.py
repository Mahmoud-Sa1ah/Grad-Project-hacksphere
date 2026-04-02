#!/usr/bin/env python3
"""Reverse Engineering Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string

app = Flask(__name__)
FLAG = "HackSphere{r3v3rs3_3ng1n33r1ng}"

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Courier New',monospace;background:#0d0d0d;color:#00e5ff;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#00e5ff;font-size:24px;margin-bottom:8px}
.card{background:#111;border:1px solid #1e1e1e;border-radius:8px;padding:20px;margin-bottom:16px}
.card h3{color:#00e5ff;margin-bottom:12px}
pre{background:#080808;padding:12px;border-radius:6px;font-size:12px;overflow-x:auto;color:#00bcd4;line-height:1.6}
input{width:100%;padding:10px;margin:8px 0;border:1px solid #1e1e1e;border-radius:6px;background:#080808;color:#00e5ff;font-family:monospace}
button{padding:10px 20px;border:1px solid #00e5ff;border-radius:6px;background:transparent;color:#00e5ff;cursor:pointer;font-family:monospace;margin-top:8px}
button:hover{background:#00e5ff;color:#000}
.nav{margin-bottom:20px;display:flex;gap:8px;flex-wrap:wrap}
.nav a{color:#00e5ff;text-decoration:none;padding:6px 12px;border:1px solid #1e1e1e;border-radius:4px;font-size:12px}
.hint{color:#333;font-size:11px;margin-top:12px}
.success{color:#00e676;border-color:#00e676}
code{background:#080808;padding:2px 6px;border-radius:3px;font-size:12px}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>🔬 Reverse Engineering Challenge</h1>
<div class="nav">
<a href="/">🏠 Overview</a>
<a href="/binary">📦 Binary</a>
<a href="/disasm">🔍 Disassembly</a>
<a href="/decompile">📝 Decompile</a>
<a href="/solve">🏁 Submit</a>
</div>
<div class="card">
<h3>Challenge</h3>
<pre>A password-checking binary has been provided.
Your mission: Reverse engineer the binary to find the password.

The binary performs a series of transformations on the input
and compares it against a stored hash. 

Analyze the disassembly, understand the algorithm,
and recover the original password.

Tools: Ghidra, IDA, or manual analysis</pre>
</div>
</div>
"""

BINARY = STYLE + """
<div class="container">
<h1>📦 Binary Info</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>$ file crackme</h3>
<pre>crackme: ELF 64-bit LSB executable, x86-64, statically linked, not stripped</pre>
</div>
<div class="card">
<h3>$ strings crackme | grep -i pass</h3>
<pre>Enter password: 
Wrong password!
Access granted!
check_password
transform_char
validate_input</pre>
</div>
<div class="card">
<h3>$ strings crackme | grep -i flag</h3>
<pre>flag_encrypted: 7b 65 78 70 6c 6f 72 65 7d</pre>
<div class="hint">💡 Those hex bytes decode to ASCII... but that's not the actual flag. Check the algorithm!</div>
</div>
</div>
"""

DISASM = STYLE + """
<div class="container">
<h1>🔍 Disassembly Analysis</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>check_password function</h3>
<pre>0x401000 &lt;check_password&gt;:
  push   rbp
  mov    rbp, rsp
  sub    rsp, 0x40
  
  ; Store expected values
  mov    BYTE [rbp-0x20], 0x73    ; 's' XOR 0x00 = 's'
  mov    BYTE [rbp-0x1f], 0x33    ; '3' XOR 0x00 = '3'  
  mov    BYTE [rbp-0x1e], 0x63    ; 'c' XOR 0x00 = 'c'
  mov    BYTE [rbp-0x1d], 0x72    ; 'r' XOR 0x00 = 'r'
  mov    BYTE [rbp-0x1c], 0x33    ; '3' XOR 0x00 = '3'
  mov    BYTE [rbp-0x1b], 0x74    ; 't' XOR 0x00 = 't'
  mov    BYTE [rbp-0x1a], 0x5f    ; '_' XOR 0x00 = '_'
  mov    BYTE [rbp-0x19], 0x6b    ; 'k' XOR 0x00 = 'k'
  mov    BYTE [rbp-0x18], 0x33    ; '3' XOR 0x00 = '3'
  mov    BYTE [rbp-0x17], 0x79    ; 'y' XOR 0x00 = 'y'

  ; Compare input char by char
  xor    ecx, ecx           ; counter = 0
.loop:
  movzx  eax, BYTE [rdi+rcx]  ; input[i]
  xor    al, 0x00              ; transform: XOR with 0x00 (identity)
  cmp    al, BYTE [rbp-0x20+rcx]
  jne    .fail
  inc    ecx
  cmp    ecx, 10
  jl     .loop
  
  ; Password correct!
  mov    eax, 1
  leave
  ret
  
.fail:
  xor    eax, eax
  leave
  ret</pre>
</div>
<div class="hint">💡 Read the hex bytes stored at [rbp-0x20] through [rbp-0x17]. Convert to ASCII to get the password.</div>
</div>
"""

DECOMPILE = STYLE + """
<div class="container">
<h1>📝 Decompiled Code</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Ghidra Decompilation</h3>
<pre>int check_password(char *input) {
    char expected[] = {
        0x73, 0x33, 0x63, 0x72,  // s 3 c r
        0x33, 0x74, 0x5f, 0x6b,  // 3 t _ k
        0x33, 0x79, 0x00         // 3 y \\0
    };
    
    for (int i = 0; i < 10; i++) {
        if ((input[i] ^ 0x00) != expected[i]) {
            return 0;  // Wrong!
        }
    }
    return 1;  // Correct!
}

int main() {
    char input[64];
    printf("Enter password: ");
    scanf("%63s", input);
    
    if (check_password(input)) {
        printf("Access granted!\\n");
        // Prints flag from /opt/flag.txt
    } else {
        printf("Wrong password!\\n");
    }
    return 0;
}</pre>
</div>
<div class="hint">💡 The XOR key is 0x00 (identity), so the expected bytes ARE the password directly: 0x73,0x33,0x63,0x72,0x33,0x74,0x5f,0x6b,0x33,0x79 = "s3cr3t_k3y"</div>
</div>
"""

SOLVE = STYLE + """
<div class="container">
<h1>🏁 Submit Password</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Enter the crackme password:</h3>
<form method="POST">
<input name="password" placeholder="Recovered password..." value="{{ pw }}">
<button type="submit">Submit</button>
</form>
</div>
{% if flag %}
<div class="card success" style="border:1px solid #00e676">
<pre>
$ ./crackme
Enter password: {{ pw }}
Access granted!

$ cat /opt/flag.txt
{{ flag }}

🎉 Binary reversed! Challenge complete!</pre>
</div>
{% elif error %}
<div class="card" style="border-color:#ff5252"><pre style="color:#ff5252">Wrong password! Analyze the binary more carefully.</pre></div>
{% endif %}
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/binary")
def binary():
    return render_template_string(BINARY)

@app.route("/disasm")
def disasm():
    return render_template_string(DISASM)

@app.route("/decompile")
def decompile():
    return render_template_string(DECOMPILE)

@app.route("/solve", methods=["GET","POST"])
def solve():
    if request.method == "POST":
        pw = request.form.get("password","").strip()
        if pw == "s3cr3t_k3y":
            return render_template_string(SOLVE, pw=pw, flag=FLAG, error=False)
        return render_template_string(SOLVE, pw=pw, flag=None, error=True)
    return render_template_string(SOLVE, pw="", flag=None, error=False)

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
