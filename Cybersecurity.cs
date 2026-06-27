using System.Media;

namespace Awareness
{
    public class Cybersecurity
    {
        public string InvalidMessage()
        {
            return
@"I'm sorry, I didn't quite understand that request.

You can try asking about:

• Password protection
• Phishing attacks
• Safe internet browsing
• Malware threats
• Online privacy

You may also use these commands:

• REMEMBER
• TELL ME MORE
• EXIT";
        }

        public string GoodbyeMessage(string userName)
        {
            return
$@"Goodbye {userName},

Thank you for using the Cybersecurity Awareness Bot.

Before you go, keep these safety tips in mind:
• Always use strong and unique passwords
• Be careful with unknown links or emails
• Never share sensitive personal details online
• Keep your software and devices updated regularly";
        }
    }
}