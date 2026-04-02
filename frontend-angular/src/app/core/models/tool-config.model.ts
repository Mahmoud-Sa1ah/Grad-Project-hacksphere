export interface ToolConfig {
    iconName: string;
    color: string;
    bg: string;
    placeholder: string;
    kbWhatIs: string;
    kbPrevention: string[];
}

export const TOOL_CONFIGS: Record<string, ToolConfig> = {
    "Web Security": {
        iconName: "lucideGlobe",
        color: "text-blue-500",
        bg: "bg-blue-50",
        placeholder: "https://example.com or scanme.nmap.org",
        kbWhatIs: "Web Security tools analyze web applications for vulnerabilities like SQL Injection, XSS, and more.",
        kbPrevention: [
            "Validate and sanitize all user inputs",
            "Use Content Security Policy (CSP) headers",
            "Regularly scan with automated tools",
            "Keep dependencies updated"
        ]
    },
    "Network": {
        iconName: "lucideActivity",
        color: "text-green-500",
        bg: "bg-green-50",
        placeholder: "example.com or scanme.nmap.org",
        kbWhatIs: "Network tools scan for open ports, active hosts, DNS records, and SSL/TLS configurations.",
        kbPrevention: [
            "Close unnecessary ports and services",
            "Implement strict firewall rules",
            "Segment critical network zones",
            "Use IDS/IPS for monitoring"
        ]
    },
    "Reconnaissance": {
        iconName: "lucideSearch",
        color: "text-cyan-500",
        bg: "bg-cyan-50",
        placeholder: "example.com",
        kbWhatIs: "Reconnaissance tools discover subdomains, email addresses, and attack surface information passively.",
        kbPrevention: [
            "Minimize exposed services and metadata",
            "Use SPF, DKIM, and DMARC for email security",
            "Monitor for subdomain takeover risks",
            "Remove unnecessary DNS records"
        ]
    },
    "Auth & Crypto": {
        iconName: "lucideKey",
        color: "text-indigo-500",
        bg: "bg-indigo-50",
        placeholder: "JWT token, hash file, or cipher text",
        kbWhatIs: "Auth & Crypto tools analyze password hashes, JWT tokens, and cryptographic implementations.",
        kbPrevention: [
            "Use strong, modern algorithms (AES-256, RSA-2048+)",
            "Never roll your own crypto",
            "Securely manage encryption keys",
            "Salt and hash passwords properly"
        ]
    },
    "File Analysis": {
        iconName: "lucideEye",
        color: "text-purple-500",
        bg: "bg-purple-50",
        placeholder: "Upload a file for analysis",
        kbWhatIs: "File Analysis tools extract metadata, check file signatures, analyze binary entropy, and inspect PE headers.",
        kbPrevention: [
            "Validate file types on upload",
            "Strip metadata from user-uploaded files",
            "Scan uploaded files for malware",
            "Enforce file size limits"
        ]
    },
    "API Security": {
        iconName: "lucideDatabase",
        color: "text-orange-500",
        bg: "bg-orange-50",
        placeholder: "https://api.example.com/graphql",
        kbWhatIs: "API Security tools validate OpenAPI specs, check GraphQL introspection, and test for common API vulnerabilities.",
        kbPrevention: [
            "Disable introspection in production",
            "Implement rate limiting on all endpoints",
            "Validate input schemas strictly",
            "Use authentication on all API routes"
        ]
    },
    "DevSecOps": {
        iconName: "lucideShield",
        color: "text-red-500",
        bg: "bg-red-50",
        placeholder: "Docker image name (e.g. nginx:latest)",
        kbWhatIs: "DevSecOps tools scan container images for known vulnerabilities and security misconfigurations.",
        kbPrevention: [
            "Scan images before deployment",
            "Use minimal base images",
            "Keep images updated regularly",
            "Run containers as non-root"
        ]
    }
};

export const DEFAULT_CONFIG: ToolConfig = {
    iconName: "lucideShield",
    color: "text-gray-500",
    bg: "bg-gray-50",
    placeholder: "Target to analyze...",
    kbWhatIs: "This security tool allows for specialized analysis and testing. Consult the documentation for specific usage instructions.",
    kbPrevention: [
        "Follow the Principle of Least Privilege",
        "Maintain comprehensive audit logs",
        "Keep systems patched and updated",
        "Conduct regular security assessments"
    ]
};
