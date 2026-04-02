#!/usr/bin/env python3
"""Wireless Network Security Lab - HackSphere CTF"""
from flask import Flask, request, render_template_string
import hashlib

app = Flask(__name__)
FLAG = "HackSphere{w1r3l3ss_cr4ck3d}"
WPA_PASSWORD = "sunshine1"

STYLE = """
<style>
*{margin:0;padding:0;box-sizing:border-box}
body{font-family:'Courier New',monospace;background:#0a0f0a;color:#39ff14;min-height:100vh}
.container{max-width:800px;margin:0 auto;padding:40px 20px}
h1{color:#39ff14;font-size:24px;margin-bottom:8px}
.card{background:#0d140d;border:1px solid #1a2f1a;border-radius:8px;padding:20px;margin-bottom:16px}
.card h3{color:#39ff14;margin-bottom:12px}
pre{background:#050a05;padding:12px;border-radius:6px;font-size:12px;overflow-x:auto;color:#2db82d;line-height:1.6}
input{width:100%;padding:10px;margin:8px 0;border:1px solid #1a2f1a;border-radius:6px;background:#050a05;color:#39ff14;font-family:monospace}
button{padding:10px 20px;border:1px solid #39ff14;border-radius:6px;background:transparent;color:#39ff14;cursor:pointer;font-family:monospace;margin-top:8px}
button:hover{background:#39ff14;color:#000}
.nav{margin-bottom:20px;display:flex;gap:8px;flex-wrap:wrap}
.nav a{color:#39ff14;text-decoration:none;padding:6px 12px;border:1px solid #1a2f1a;border-radius:4px;font-size:12px}
.hint{color:#1a3a1a;font-size:11px;margin-top:12px}
.success{color:#39ff14;border-color:#39ff14}
</style>
"""

HOME = STYLE + """
<div class="container">
<h1>📡 Wireless Security Lab</h1>
<div class="nav">
<a href="/">📡 Scan</a>
<a href="/capture">📦 Capture</a>
<a href="/crack">🔓 Crack</a>
<a href="/connect">🔌 Connect</a>
</div>
<div class="card">
<h3>$ airodump-ng wlan0mon</h3>
<pre> CH  9 ][ Elapsed: 30s

 BSSID              PWR  Beacons  #Data  CH  ENC   ESSID
 AA:BB:CC:DD:EE:01  -42  125      340    6   WPA2  CyberCorp-Internal  ← Target!
 11:22:33:44:55:66  -67  89       12     1   WPA2  Neighbors-WiFi
 FF:EE:DD:CC:BB:AA  -78  45       0      11  OPN   FreeWiFi
 
 BSSID              STATION            PWR   Rate  Packets
 AA:BB:CC:DD:EE:01  00:11:22:33:44:55  -35   54e   185      ← Client connected!</pre>
</div>
<div class="hint">💡 CyberCorp-Internal uses WPA2. Capture the handshake, then crack the password.</div>
</div>
"""

CAPTURE = STYLE + """
<div class="container">
<h1>📦 Handshake Capture</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>$ aireplay-ng -0 5 -a AA:BB:CC:DD:EE:01 wlan0mon</h3>
<pre>Sending DeAuth packets to: AA:BB:CC:DD:EE:01
Sending DeAuth (5): 00:11:22:33:44:55
Sending DeAuth (5): 00:11:22:33:44:55

[✓] Client disconnected!
[✓] Re-association detected!
[✓] WPA Handshake captured: AA:BB:CC:DD:EE:01

Saved to: handshake-01.cap</pre>
</div>
<div class="card">
<h3>Captured Handshake Details</h3>
<pre>BSSID: AA:BB:CC:DD:EE:01
ESSID: CyberCorp-Internal
Key Type: WPA2-PSK
Handshake: Complete (4/4 EAPOL frames)
PMKID: 4a3b2c1d5e6f7a8b9c0d1e2f3a4b5c6d

Go to the Crack page to brute-force the password!</pre>
</div>
</div>
"""

CRACK_PAGE = STYLE + """
<div class="container">
<h1>🔓 WPA2 Password Cracking</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>$ aircrack-ng handshake-01.cap -w wordlist.txt</h3>
<pre>Reading packets... done
Opening handshake-01.cap... done

Aircrack-ng 1.7
[00:00:00] Testing passwords from wordlist...

Hint: The password is a common word + number (8+ chars)
Examples from rockyou.txt: password1, sunshine1, football1...</pre>
</div>
<div class="card">
<h3>Enter the cracked WPA2 password:</h3>
<form method="POST">
<input name="password" placeholder="WPA2 password..." value="{{ pw }}">
<button type="submit">Verify</button>
</form>
</div>
{% if success %}
<div class="card success" style="border:1px solid #39ff14">
<pre>KEY FOUND! [ {{ pw }} ]

Master Key: 4a3b2c1d5e6f7a8b9c0d1e2f3a4b5c6d
Transient Key: a1b2c3d4e5f6...

✅ Proceed to Connect page!</pre>
</div>
{% elif error %}
<div class="card" style="border-color:#ff4444"><pre style="color:#ff4444">❌ KEY NOT FOUND. Try another password.</pre></div>
{% endif %}
</div>
"""

CONNECT = STYLE + """
<div class="container">
<h1>🔌 Connect to Network</h1>
<div class="nav"><a href="/">← Back</a></div>
<div class="card">
<h3>Connect to CyberCorp-Internal</h3>
<form method="POST">
<input name="password" placeholder="WPA2 password" type="password">
<button type="submit">Connect</button>
</form>
</div>
{% if flag %}
<div class="card success" style="border:1px solid #39ff14">
<pre>
$ nmcli dev wifi connect CyberCorp-Internal password {{ pw }}
[✓] Connected to CyberCorp-Internal
[✓] IP: 192.168.1.105
[✓] Gateway: 192.168.1.1

$ curl http://192.168.1.1/admin/flag.txt
{{ flag }}

🎉 Network compromised! Challenge complete!</pre>
</div>
{% elif error %}
<div class="card" style="border-color:#ff4444"><pre style="color:#ff4444">Connection failed: Wrong password</pre></div>
{% endif %}
</div>
"""

@app.route("/")
def index():
    return render_template_string(HOME)

@app.route("/capture")
def capture():
    return render_template_string(CAPTURE)

@app.route("/crack", methods=["GET","POST"])
def crack():
    if request.method == "POST":
        pw = request.form.get("password","")
        if pw == WPA_PASSWORD:
            return render_template_string(CRACK_PAGE, pw=pw, success=True, error=False)
        return render_template_string(CRACK_PAGE, pw=pw, success=False, error=True)
    return render_template_string(CRACK_PAGE, pw="", success=False, error=False)

@app.route("/connect", methods=["GET","POST"])
def connect():
    if request.method == "POST":
        pw = request.form.get("password","")
        if pw == WPA_PASSWORD:
            return render_template_string(CONNECT, pw=pw, flag=FLAG, error=False)
        return render_template_string(CONNECT, pw="", flag=None, error=True)
    return render_template_string(CONNECT, pw="", flag=None, error=False)

if __name__ == "__main__":
    app.run(host="0.0.0.0", port=80)
