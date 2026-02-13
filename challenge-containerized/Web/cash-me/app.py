from flask import Flask, request, render_template_string, render_template
import os

app = Flask(__name__)

FLAG = "HackSphere{Ha@ck_The_3ky_web}"

@app.route('/')
def index():
    return render_template('index.html')

@app.route('/login', methods=['GET', 'POST'])
def login():
    error = None
    if request.method == 'POST':
        username = request.form.get('username', '')
        password = request.form.get('password', '')

        # Vulnerable SQL-like check (simulated)
        if username == "admin" and password == "admin":
            return render_template('dashboard.html', flag=FLAG)
        
        # Template injection vulnerability
        if "{{" in username:
            try:
                rendered = render_template_string(f"Invalid user: {username}")
                return render_template('login.html', error=rendered)
            except:
                pass
        
        error = "Invalid credentials. Try harder!"
    
    return render_template('login.html', error=error)

@app.route('/about')
def about():
    return render_template('about.html')

@app.route('/robots.txt')
def robots():
    return """User-agent: *
Disallow: /secret-backup/

# Note to self: admin creds are admin:admin
# TODO: change default password before deployment
"""

@app.route('/secret-backup/')
def secret_backup():
    return f"""
    <html>
    <head><title>Backup</title></head>
    <body style="background:#1a1a2e;color:#e0e0e0;font-family:monospace;padding:40px;">
        <h2>🚨 Backup Configuration</h2>
        <pre>
DATABASE_URL=mysql://root:password123@localhost/cashme
ADMIN_USER=admin
ADMIN_PASS=admin
FLAG={FLAG}
        </pre>
        <p style="color:#ff6b6b;">⚠️ This file should NOT be publicly accessible!</p>
    </body>
    </html>
    """

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=80, debug=False)
