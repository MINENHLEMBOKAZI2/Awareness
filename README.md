Cybersecurity Awareness Bot
Project Overview
The Cybersecurity Awareness Bot is an interactive C# WPF application designed to educate users about cybersecurity concepts in a simple and engaging way. It simulates a chatbot that teaches users about online safety, quizzes them on cybersecurity knowledge, and stores basic user interaction data.
The system includes:
- A conversational chatbot
- Cybersecurity quiz system
- Task management feature
- Memory storage (user name + preferences)
- Activity logging system
-  Features
Chatbot Interaction
- Greets the user and requests their name on startup
- Provides explanations on:
  - Password security
  - Phishing attacks
  - Safe browsing
  - Malware threats
  - Online privacy
- Responds intelligently based on user input
Memory System
- Stores user name
- Remembers favourite cybersecurity topic
- Saves conversation history locally (`memory.txt`)
Quiz System
- Interactive cybersecurity quiz
- Multiple-choice / text-based answers
- Real-time scoring system
- Final performance feedback:
  - Excellent
  - Good
  - Average
  - Needs improvement
Task Manager
- Add cybersecurity-related tasks
- Set reminder dates
- Mark tasks as completed
- Delete tasks
- Stores tasks in MySQL database
Activity Log
- Tracks user actions:
  - Quiz started/completed
  - Tasks added or deleted
  - NLP commands used
- Logs saved in `activitylog.txt`
Reminder System
- Timer-based reminder alerts
- Notifies user when task deadline is reached
- Natural Language Processing (NLP)
Supports commands like:
- “add task …”
- “delete task …”
- “complete task …”
- “show tasks”
- “activity log”
- “set reminder”
- Technologies Used
- C# (.NET WPF)
- MySQL Database
- XAML (UI Design)
- System.IO (File handling)
- DispatcherTimer (Reminders)
- OOP Principles
