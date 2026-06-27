using System;
using System.Collections;
using System.Windows;
using System.Windows.Input;

namespace CyberSecurityChatbot
{

    public partial class MainWindow : Window
    {

        private ChatBot _chatBot;
        private TaskManager taskManager =
         new TaskManager();

        private QuizManager quizManager =
            new QuizManager();
        public MainWindow()
        {
            InitializeComponent();

            _chatBot = new ChatBot();

            LoadAsciiArt();

            LoadTasks();

            AppendBotMessage(
                _chatBot.GetGreeting());
        }
        private void LoadTasks()
        {
            if (dgTasks != null)
            {
                dgTasks.ItemsSource = null;
                dgTasks.ItemsSource =
                    taskManager.GetAllTasks();
            }
        }
        // Load ASCII art in the header
        private void LoadAsciiArt()
        {
            AsciiArtBlock.Text =
@"============================

 CYBER SECURITY AWARENESS BOT

 =============================

[STAY SAFE ONLINE]";
        }




        // Send button click event
        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        // Enter key triggers send
        private void UserInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        // Main method to handle user input
        private void SendMessage()
        {
            string input = UserInput.Text;

            if (string.IsNullOrWhiteSpace(input))
                return;

            AppendUserMessage(input);

            string response = _chatBot.ProcessInput(input, _chatBot.GetActivityLogger());

            AppendBotMessage(response);

            UserInput.Clear();
        }

        // Append user message to chat display
        private void AppendUserMessage(string message)
        {
            ChatDisplay.Text += "\n👤 You: " + message + "\n";
        }

        // Append bot message to chat display
        private void AppendBotMessage(string message)
        {
            ChatDisplay.Text += "\n🤖 Bot: " + message + "\n";
        }


    }

    internal class QuizManager
    {
    }

    internal class TaskManager
    {
        public TaskManager()
        {
        }

        internal static void AddTask(string input, string v1, string v2)
        {
            throw new NotImplementedException();
        }

        internal static void GetRecentLog(string input, string v1, string v2)
        {
            throw new NotImplementedException();
        }


        internal IEnumerable GetAllTasks()
        {
            throw new NotImplementedException();
        }
    }
}