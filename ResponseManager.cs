using System;
using System.Collections.Generic;
using System.Text;

namespace CSBot_Part2
{
    internal class ResponseManager
    {
        private String Question;
        private String Answer;
        Random random = new Random();
        
        public String Responses(String topicNum, String question)
        {

            if (topicNum == "1")
            {
                return Answer = SocialEngineeringAnswers(question);
            }
            else if (topicNum == "2")
            {
                return Answer = MalwareAnswers(question);
            }
            else if (topicNum == "3")
            {
                return Answer = PasswordSecurityAnswers(question);
            }
            else
            {
                return Answer = GeneralAnswers(question);
            }

        }
        //Answers all question regarding social engineering
        public String SocialEngineeringAnswers(String Question)
        {
            string[] defintionKeywords = {"what is","what's","definition","explain","describe","tell me about", "meaning"};
            string[] attackKeywords = {"operate", "work", "carry out", "perform"};
            string[] typeKeywords = {"types", "examples", "kind", "list", "forms"};
            string[] preventKeywords = {"prevent", "protect", "avoid", "safe", "defence", "avoid"};
            string[] dangerKeywords = {"risks", "risky", "risk", "threat", "harm", "danger", "dangerous"};


            if (defintionKeywords.Any(keyword => Question.ToLower().Contains(keyword)) && Question.ToLower().Contains("social engineering"))
            {
                return RandomResponse(new List<String>
                {"Social engineering is a cyber attack that manipulates people into revealing confidential information",
                  "It Involves psychological tricks used to get users to share sensitive data like passwords",
                  "Social enigneering exploits human trust to gain unathorized access to systems or data"
                });
            }
            else if (Question.ToLower().Contains("attack") && attackKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
            {
                return RandomResponse(new List<String>
                { "They exploit human emotions like fear or trust to trick victims into sharing confidential information",
                  "Attackers pretend to be trusted sources to deceive users into revealing sensitive data.",
                  "They use urgency or authority to manipulate people into making unsafe decisions."
                });
            }
            else if (typeKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
            {
                return RandomResponse(new List<String>
                { "Common types include phishing, baiting, pretexting, and tailgating",
                  "Examples are phishing emails, pharming, and vishing calls",
                  "Some attacks include spear phishing, impersonation, and dumpster diving"
                });
            }
            else if (preventKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
            {
                return RandomResponse(new List<String>
                { "Always verify requests and avoid clicking suspicious links",
                  "Use strong Passwords and enable multi-factor authentication",
                  "Be cautios of Unsolicited messages and never share sensitive info blindly"
                });
            }
            else if (dangerKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
            {
                return RandomResponse(new List<String>
                { "It can cause data breaches and financial loss.",
                  "It targets human weakness, making it hard to detect",
                  "One Compromised person can expose an entire organization"
                });
            }
            else
            {
                return RandomResponse(new List<String>
                { "I am not sure I understand your question please rephrase",
                  "Ask me about types, prevention or dangers of social engineering"
                });
            }

        }

        //Answers all question regarding malware
        public String MalwareAnswers(String Question)
        {
            string[] defintionKeywords = {"what is", "what's", "definition", "explain", "describe", "tell me about", "meaning", "what are malwares" };
            string[] spreadKeywords = {"travel", "propagate", "infect", "get in","transmitted","propagate","spread"};
            string[] typeKeywords = {"types", "examples", "kind", "list", "forms" };
            string[] detectKeywords = {"detect", "find", "signs", "identify", "symptoms", "tell if"};
            string[] protectKeywords = {"protect","prevent", "avoid", "defend"};

            if (defintionKeywords.Any(keyword => Question.ToLower().Contains(keyword)) && Question.ToLower().Contains("malware"))
                {
                    return RandomResponse(new List<String>
                {"Malware is a malicious software designed to harm, exploit, or disrupt computers and networks",
                  "It refers to any program or file intended to damage or gain unathorized access to a system",
                  "Malware is a software created by attackers to steal data, spy on users, or break systems."
                });
                }
                else if (spreadKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
                {
                    return RandomResponse(new List<String>
                { "Malware spreads through infected downloads, email attachments, and malicious website",
                  "It can be propagate via phishing emails, USB devices, or compromised software updates.",
                  "Attackers distribute malware through links, ads, or vulnerabilities in outdated systems."
                });
                }
                else if (typeKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
                {
                    return RandomResponse(new List<String>
                { "Common types include viruses, worms, trojans, ransomware, and spyware",
                  "Examples of malware include viruses that replicate, trojans that disguise themselves, and ransomware that locks files.",
                  "Malware categories range from adware and keyloggers to rootkits and ransomware"
                });
                }
                else if (detectKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
                {
                    return RandomResponse(new List<String>
                { "Signs include slow performance, unexpected pop-ups, and unknown programs running",
                  "You may notice unusual behaviour like crashes, high data usage, or unauthorized access",
                  "AntiVirus alerts, system lag, and strange files can indicate malware infection"
                });
                }
                else if (protectKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
                {
                    return RandomResponse(new List<String>
                { "Use antivirus software, keep systems updated, and avoid suspious links or downloads",
                  "Regular updates, strong passwords, and cautions browsing help prevent malware attacks",
                  "Installing security tools and avoiding unknown attachments can reduce your risks"
                });
                }
                else
                {
                    return RandomResponse(new List<String>
                { "I am not sure I understand your question please rephrase",
                  "Ask me about types, prevention or definition of malware"
                });
                }
         }
        //Answers all question regarding password security and authentication
        public String PasswordSecurityAnswers(String Question)
        {
            string[] defintionKeywords = { "what is", "what's", "definition", "explain", "describe", "tell me about", "meaning" };
            string[] authenticationKeywords = {"why", "importance", "important"};
            string[] strongKeywords = {"create", "make", "generate", "good", "tips","secure","strong"};
            string[] mfaKeywords = {"what is", "", "definition", "explain", "describe", "tell me about", "meaning" };
            string[] compromisedKeywords = { "compromised", "stolen", "hacked", "leak", "exposed", "what do i do", "what should i do"};

            if (defintionKeywords.Any(keyword => Question.ToLower().Contains(keyword) && Question.ToLower().Contains("password security")))
            {
                return RandomResponse(new List<String>
                { "Password security refers to the practice used to create and protect passwords so that unauthorized users cannot access accounts",
                  "It involoves creating strong, unique passwords and managing them safely to prevent hacking or data breaches",
                  "Password security is the process of safeguarding user credentials through techniques like encryption, complexity rules, and secure storage."
                });
            }
            else if (Question.ToLower().Contains("authentication") && authenticationKeywords.Any(keyword => Question.ToLower().Contains(keyword)))
            {
                return RandomResponse(new List<String>
                { "Authentication ensures that only authorized users can access a system, protecting sensitive information from unauthorized access. ",
                  "It verifies a user's identity before granting access,helping prevent fraud and cyberattacks",
                  "Authentication is important because it adds a layer of security that confirms users are who they claim to be."
                });
            }
            else if (strongKeywords.Any(keyword => Question.ToLower().Contains(keyword) && Question.ToLower().Contains("password")))
            {
                return RandomResponse(new List<String>
                { "Use a mix of uppercase and lowwercase letters, numbers, and special characters, and avoid common words or patterns",
                  "Create long passwords(at 12 character) that are unique and not resued across different accounts.",
                  "Consider using a passphrase or a password manager to generate and store complec passwords securely"
                });
            }
            else if (mfaKeywords.Any(keyword => Question.ToLower().Contains(keyword) && (Question.ToLower().Contains("multi-factor authentication") || Question.ToLower().Contains("mfa"))))
            {
                return RandomResponse(new List<String>
                { "MFA is a security mehtod that requires users to provide 2 or more verification factors to gain access",
                  "It combines somthing you know(password), something you have (phone), and/or something you are (fingerprints)",
                  "Multi-factor authentication adds extra protection by requiring additional steps beyondjust a password"
                });
            }
            else if (compromisedKeywords.Any(keyword => Question.ToLower().Contains(keyword) && Question.ToLower().Contains("password")))
            {
                return RandomResponse(new List<String>
                { "Immediately change your password and enable MFA on the affected account",
                  "Update your password to a strong, unique one and check for any suspicious activity.",
                  "Reset your password, log out of all sessions, and monitor your account for unusal behaviour."
                });
            }
            else
            {
                return RandomResponse(new List<String>
                { "I am not sure I understand your question please rephrase",
                  "Ask me about MFA and tips for  Strong password etc.... "
                });
            }

        }
        //Provide answers to question that is out of the topic menu
        public String GeneralAnswers(String Question)
        {
            {
                string[] definitionKeywords = { "what is", "what's", "definition", "explain", "describe", "tell me about", "meaning" };

                if (Question.ToLower().Contains("safe browsing"))
                {
                    return RandomResponse(new List<String>
                { "Safe browsing practices include avoiding suspicious links, using secure websites (HTTPS), and not downloading file from untrusted sources",
                  "It involves being cautious online by verifying websites, avoiding pop-ups, and not sharing personal information on unknown platforms",
                  "Safe browsing means protecting yourself online by using trusted sites, keeping your browser updated, and avoiding risky downloads"
                });
                }
                else if (Question.ToLower().Contains("different passwords") || Question.ToLower().Contains("different accounts"))
                {
                    return RandomResponse(new List<String>
                { "Using different passwords prevent hackers from accessing multiple accounts if one password is compromised",
                  "It reduces the risk of a single data breach affecting all your accounts.",
                  "If you reuse passwords, attackers can perfor, credential stuffing and gain acess to other services"
                });
                }
                else if (definitionKeywords.Any(keyword => Question.ToLower().Contains(keyword) && Question.ToLower().Contains("firewall")))
                {
                    return RandomResponse(new List<String>
                { "A firewall is a security system that monitors and controls incoming and outgoing network traffic",
                  "It acts as a barrier between your device and potential threats from the internet",
                  "Firewalls help block unauthorized access while allowing safe communication."
                });
                }
                else if (Question.ToLower().Contains("phishing attack"))
                {
                    return RandomResponse(new List<String>
                { "Phishing emails often contain suspicious links, urgent language, or requests for personal information",
                  "They may come from fake addresses that look similar to legitimate comapnies.",
                  "If a message asks for sensitive information unexpectedly, it is likely a phishing attempt."
                });
                }
                else if (definitionKeywords.Any(keyword => Question.ToLower().Contains(keyword) && Question.ToLower().Contains("vpn")))
                {
                    return RandomResponse(new List<String>
                { "A VPN creates a secure, encrypted connection between your device and the internet.",
                  "It hides your IP address and protects your online activity from being tracked.",
                  "VPNs are commonly used to improve privacy and secure data on public networks."
                });
                }
                else if (Question.ToLower().Contains("password manager"))
                {
                    return RandomResponse(new List<String>
                { "A password manager securely stores and generate passwords for your accounts.",
                  "It is a tool that helps you manage multiple strong passwords without remembering them all",
                  "Password managers encrypt your login credentials and allow easy access through a master password."
                });
                }
                else if (Question.ToLower().Contains("how are you"))
                {
                    return RandomResponse(new List<String>
                { "I do not respond to such question",
                  "I am just a bot for cybersecurity awareness"
                });
                }
                else if (Question.ToLower().Contains("what is your purpose"))
                {
                    return RandomResponse(new List<String>
                { "I am here to assist you stay safe online",
                  "It is to educate users about cybersecurity"
                });
                }
                else
                {
                    return RandomResponse(new List<String>
               { "I am not sure I understand your question please rephrase choose from the predefined topic",
                 "I did not quite understand that, try selecting from a topic or ask about cybersecurity"
                });
                }

            }
        }
        // This allows for the answers to be selected at random
        String RandomResponse(List<String> responses)
        {
            int index = random.Next(responses.Count);
            return responses[index];
        }


    }
}
