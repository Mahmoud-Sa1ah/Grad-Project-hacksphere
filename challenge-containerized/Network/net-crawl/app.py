#!/usr/bin/env python3
"""Network Penetration Testing Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string
import hashlib

app = Flask(__name__)

FLAG = "HackSphere{n3tw0rk_p3nt3st_pr0}"

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Courier New',monospace;background:#0a0a0a;color:#00ff41;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#00ff41;font-size:24px;margin-bottom:8px}
h2{color:#008f20;font-size:13px;font-weight:normal;margin-bottom:24px}
.card{background:#111;border:1px solid #1a1a1a;border-radius:8px;padding:20px;margin-bottom:16px}
.card h3{color:#00ff41;margin-bottom:12px;font-size:15px}
pre{background:#050505;padding:12px;border-radius:6px;font-size:13px;overflow-x:auto;color:#00cc33;line-height:1.5}
input{width:100%;padding:10px;margin:8px 0;border:1px solid #1a1a1a;border-radius:6px;background:#0a0a0a;color:#00ff41;font-family:monospace}
button{padding:10px 20px;border:1px solid #00ff41;border-radius:6px;background:transparent;color:#00ff41;cursor:pointer;font-family:monospace;margin-top:8px}
button:hover{background:#00ff41;color:#000}
.nav{margin-bottom:20px;display:flex;gap:8px;flex-wrap:wrap}
.nav a{color:#00ff41;text-decoration:none;padding:6px 12px;border:1px solid #1a1a1a;border-radius:4px;font-size:12px}
.hint{color:#444;font-size:11px;margin-top:12px}
.success{color:#00ff41;border-color:#00ff41}
.error{color:#ff4444;border-color:#ff4444}
.port-open{color:#00ff41}
.port-closed{color:#444}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>🖧 CyberCorp Network — Pentest Lab</h1>
<h2>Target: 10.0.1.0/24 — Corporate Network Simulation</h2>
<div class="nav">
<a href="/">📡 Scan</a>
<a href="/services">🔌 Services</a>
<a href="/ftp">📁 FTP (21)</a>
<a href="/ssh">🔑 SSH (22)</a>
<a href="/smb">📂 SMB (445)</a>
<a href="/login">🔐 Admin Portal</a>
</div>
<div class="card">
<h3>$ nmap -sV 10.0.1.50</h3>
<pre>Starting Nmap scan...
PORT     STATE    SERVICE     VERSION
21/tcp   open     ftp         vsftpd 3.0.3
22/tcp   open     ssh         OpenSSH 8.9
80/tcp   open     http        Apache 2.4.54
445/tcp  open     smb         Samba 4.16.4
3306/tcp filtered mysql
8080/tcp open     http-proxy  Squid 5.2

OS: Ubuntu 22.04 LTS
MAC: 08:00:27:1A:2B:3C</pre>
</div>
<div class="hint">💡 Start by enumerating services. Check FTP for anonymous access, try default SSH creds, explore SMB shares.</div>
</div>
"""

SERVICES = STYLE + """
<div class="container">
<h1>Service Enumeration</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>$ nmap -sC -sV -p21,22,80,445,8080 10.0.1.50</h3>
<pre>PORT     SERVICE  DETAILS
21/tcp   ftp      Anonymous login allowed ← Try this!
22/tcp   ssh      Password auth enabled
80/tcp   http     Apache default page
445/tcp  smb      Guest access available
8080/tcp proxy    Requires authentication

FTP Anonymous Access:
  drw-r--r--  1  ftp  ftp  4096 Jan 15 backup/
  -rw-r--r--  1  ftp  ftp   512 Jan 15 readme.txt</pre>
</div>
</div>
"""

FTP = STYLE + """
<div class="container">
<h1>📁 FTP Server (Port 21)</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>$ ftp 10.0.1.50 — Anonymous Login</h3>
<pre>Connected to 10.0.1.50
220 Welcome to CyberCorp FTP server
Name: anonymous
331 Please specify the password.
Password: [blank]
230 Login successful.

ftp> ls
drw-r--r--  backup/
-rw-r--r--  readme.txt

ftp> cat readme.txt
=================================
CyberCorp Internal FTP
=================================
Backup credentials stored in backup/
Contact admin@cybercorp.local for access issues

ftp> cd backup
ftp> ls
-rw-r--r--  ssh_creds.txt
-rw-r--r--  network_diagram.txt

ftp> cat ssh_creds.txt
# Emergency SSH Access
# User: sysadmin
# Pass: CyberC0rp2024!
# Note: Change password ASAP!</pre>
</div>
<div class="hint">💡 Found credentials! Try SSH login with these creds.</div>
</div>
"""

SSH = STYLE + """
<div class="container">
<h1>🔑 SSH Server (Port 22)</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>SSH Login</h3>
<form method="POST" action="/ssh">
<input name="user" placeholder="Username" value="{{ user }}">
<input name="pass" placeholder="Password" type="password">
<button type="submit">Connect</button>
</form>
</div>
{% if result %}
<div class="card">
<pre>{{ result }}</pre>
</div>
{% endif %}
</div>
"""

SMB = STYLE + """
<div class="container">
<h1>📂 SMB Shares (Port 445)</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>$ smbclient -L //10.0.1.50 -N</h3>
<pre>Sharename       Type    Comment
---------       ----    -------
public          Disk    Public share
internal        Disk    Internal docs (restricted)
IPC$            IPC     IPC Service

$ smbclient //10.0.1.50/public -N
smb: \\> ls
  .                  D        0  Jan 15 10:00
  ..                 D        0  Jan 15 10:00
  welcome.txt        N      256  Jan 15 10:00
  company_policy.pdf N     4096  Jan 15 10:00

smb: \\> cat welcome.txt
Welcome to CyberCorp file server.
For internal access, authenticate with your AD credentials.
IT Support: ext. 4242
Admin SSH: see FTP backup directory</pre>
</div>
</div>
"""

LOGIN = STYLE + """
<div class="container">
<h1>🔐 Admin Portal (Port 8080)</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Squid Proxy Admin — Authentication Required</h3>
<form method="POST" action="/login">
<input name="user" placeholder="Username" value="{{ user }}">
<input name="pass" placeholder="Password" type="password">
<button type="submit">Login</button>
</form>
</div>
{% if flag %}
<div class="card success" style="border:1px solid #00ff41">
<pre>
=== ROOT ACCESS GRANTED ===

$ cat /root/flag.txt
{{ flag }}

🎉 Congratulations! You've completed the Network Pentest!
</pre>
</div>
{% elif error %}
<div class="card error" style="border-color:#ff4444"><pre>{{ error }}</pre></div>
{% endif %}
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/services")
def services():
    return render_template_string(SERVICES)

@app.route("/ftp")
def ftp():
    return render_template_string(FTP)

@app.route("/ssh", methods=["GET","POST"])
def ssh():
    if request.method == "POST":
        user = request.form.get("user","")
        pw = request.form.get("pass","")
        if user == "sysadmin" and pw == "CyberC0rp2024!":
            result = f"""$ ssh sysadmin@10.0.1.50
sysadmin@cybercorp:~$ whoami
sysadmin
sysadmin@cybercorp:~$ sudo -l
User sysadmin may run: ALL
sysadmin@cybercorp:~$ sudo cat /root/flag.txt
{FLAG}

🎉 Flag captured!"""
            return render_template_string(SSH, user=user, result=result)
        return render_template_string(SSH, user=user, result="Permission denied (password).")
    return render_template_string(SSH, user="", result=None)

@app.route("/smb")
def smb():
    return render_template_string(SMB)

@app.route("/login", methods=["GET","POST"])
def login():
    if request.method == "POST":
        user = request.form.get("user","")
        pw = request.form.get("pass","")
        if user == "sysadmin" and pw == "CyberC0rp2024!":
            return render_template_string(LOGIN, user=user, flag=FLAG, error=None)
        return render_template_string(LOGIN, user=user, flag=None, error="401 Unauthorized — Invalid credentials")
    return render_template_string(LOGIN, user="", flag=None, error=None)

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
