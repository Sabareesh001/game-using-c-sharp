using Game.Models;
using Game.Repositories;
using Game.Data;
using Game.Exceptions;

namespace Game.Services.Interact
{
    public class UserInteract
    {
        private readonly UserRepository _userRepository;
        private readonly GameRepository _gameRepository;

        public UserInteract(UserRepository userRepository, GameRepository gameRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _gameRepository = gameRepository ?? throw new ArgumentNullException(nameof(gameRepository));
        }

        public List<User> GetAllUsers()
        {
            try
            {
                return _userRepository.GetAll();
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error retrieving users: {ex.Message}");
                Console.ResetColor();
                return new List<User>();
            }
        }

        public User? GetUserById()
        {
            Console.Write("Enter user id: ");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    try
                    {
                        return _userRepository.GetById(id);
                    }
                    catch (DataAccessException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error retrieving user: {ex.Message}");
                        Console.ResetColor();
                        return null;
                    }
                }
                Console.WriteLine("Invalid input. Please enter a valid user id:");
            }
        }

        public void AddUser()
        {
            try
            {
                Console.Write("Enter username: ");
                var username = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(username))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Username cannot be empty.");
                    Console.ResetColor();
                    return;
                }

                Console.Write("Enter password: ");
                var password = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(password))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Password cannot be empty.");
                    Console.ResetColor();
                    return;
                }

                var user = new User { Username = username, Password = password };
                _userRepository.Add(user);
                
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("User created successfully!");
                Console.ResetColor();
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error creating user: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Unexpected error: {ex.Message}");
                Console.ResetColor();
            }
        }

        public void UpdateUser()
        {
            Console.Write("Enter id: ");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    try
                    {
                        User? user = _userRepository.GetById(id);
                        if (user == null)
                        {
                            Console.WriteLine("User not found. Please enter a valid user id:");
                            continue;
                        }

                        Console.WriteLine("Choose what you want to update:");
                        Console.WriteLine("1. Update username");
                        Console.WriteLine("2. Update password");
                        var choice = Console.ReadLine();
                        
                        switch (choice)
                        {
                            case "1":
                                Console.Write("Enter new username: ");
                                var newUsername = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(newUsername))
                                {
                                    user.Username = newUsername;
                                }
                                else
                                {
                                    Console.WriteLine("Username cannot be empty.");
                                    return;
                                }
                                break;
                            case "2":
                                Console.Write("Enter new password: ");
                                var newPassword = Console.ReadLine();
                                if (!string.IsNullOrWhiteSpace(newPassword))
                                {
                                    user.Password = newPassword;
                                }
                                else
                                {
                                    Console.WriteLine("Password cannot be empty.");
                                    return;
                                }
                                break;
                            default:
                                Console.WriteLine("Invalid choice. No updates made.");
                                return;
                        }

                        _userRepository.Update(user);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("User updated successfully!");
                        Console.ResetColor();
                        return;
                    }
                    catch (DataAccessException ex)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Error updating user: {ex.Message}");
                        Console.ResetColor();
                        return;
                    }
                }
                Console.WriteLine("Invalid input. Please enter a valid user id:");
            }
        }

        public bool Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Username and password cannot be empty.");
                Console.ResetColor();
                return false;
            }

            try
            {
                var users = _userRepository.GetAll();
                var user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
                
                if (user != null)
                {
                    CurrentUserSession.SetCurrentUser(user);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Login successful! Welcome, " + user.Username + "!");
                    Console.ResetColor();
                    return true;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Login failed! Invalid username or password.");
                Console.ResetColor();
                return false;
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Login error: {ex.Message}");
                Console.ResetColor();
                return false;
            }
        }

        public void StartUserInteraction()
        {
            bool loggedIn = false;
            while (!loggedIn)
            {
                try
                {
                    Console.WriteLine("Please login to continue.");
                    Console.Write("Enter username: ");
                    var username = Console.ReadLine() ?? "";
                    Console.Write("Enter password: ");
                    var password = Console.ReadLine() ?? "";
                    loggedIn = Login(username, password);
                    
                    if (!loggedIn)
                    {
                        Console.Write("Do you want to register a new account? (y/n): ");
                        string register = Console.ReadLine() ?? "";
                        if (register.ToLower().Equals("y"))
                        {
                            AddUser();
                        }
                    }
                    else
                    {
                        DisplayMainMenu();
                    }
                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    Console.ResetColor();
                }
            }
        }

        private void DisplayMainMenu()
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. Play Game");
                Console.WriteLine("2. View Past Games and Scores");
                Console.WriteLine("3. Update Profile");
                Console.WriteLine("4. Logout");
                Console.Write("Enter your choice (1-4): ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        inMenu = false;
                        break;
                    case "2":
                        ShowPastGames();
                        break;
                    case "3":
                        UpdateCurrentUserProfile();
                        break;
                    case "4":
                        CurrentUserSession.ClearCurrentUser();
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("Logged out successfully!");
                        Console.ResetColor();
                        inMenu = false;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Invalid choice. Please try again.");
                        Console.ResetColor();
                        break;
                }
            }
        }

        private void ShowPastGames()
        {
            try
            {
                int userId = CurrentUserSession.GetCurrentUserId();
                if (userId == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("User not logged in.");
                    Console.ResetColor();
                    return;
                }

                var pastGames = _gameRepository.GetByUserId(userId);
                
                if (pastGames == null || pastGames.Count == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("No past games found.");
                    Console.ResetColor();
                    return;
                }

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n--- Past Games and Scores ---");
                Console.WriteLine($"{"Game #",-10} {"Score",-15} {"Game ID",-10}");
                Console.WriteLine(new string('-', 35));
                
                for (int i = 0; i < pastGames.Count; i++)
                {
                    Console.WriteLine($"{i + 1,-10} {pastGames[i].Score,-15} {pastGames[i].Id,-10}");
                }

                int totalScore = pastGames.Sum(g => g.Score);
                double averageScore = pastGames.Count > 0 ? (double)totalScore / pastGames.Count : 0;
                
                Console.WriteLine(new string('-', 35));
                Console.WriteLine($"Total Games: {pastGames.Count}");
                Console.WriteLine($"Total Score: {totalScore}");
                Console.WriteLine($"Average Score: {averageScore:F2}");
                Console.ResetColor();
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error retrieving past games: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.ResetColor();
            }
        }

        private void UpdateCurrentUserProfile()
        {
            try
            {
                User? currentUser = CurrentUserSession.GetCurrentUser();
                if (currentUser == null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("User not logged in.");
                    Console.ResetColor();
                    return;
                }

                Console.WriteLine("\n--- Update Profile ---");
                Console.WriteLine("1. Update username");
                Console.WriteLine("2. Update password");
                Console.WriteLine("3. Cancel");
                Console.Write("Choose what you want to update: ");
                
                string choice = Console.ReadLine() ?? "";
                
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter new username: ");
                        string? newUsername = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newUsername))
                        {
                            currentUser.Username = newUsername;
                            _userRepository.Update(currentUser);
                            CurrentUserSession.SetCurrentUser(currentUser);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Username updated successfully!");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Username cannot be empty.");
                            Console.ResetColor();
                        }
                        break;
                    case "2":
                        Console.Write("Enter new password: ");
                        string? newPassword = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newPassword))
                        {
                            currentUser.Password = newPassword;
                            _userRepository.Update(currentUser);
                            CurrentUserSession.SetCurrentUser(currentUser);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Password updated successfully!");
                            Console.ResetColor();
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Password cannot be empty.");
                            Console.ResetColor();
                        }
                        break;
                    case "3":
                        Console.WriteLine("Update cancelled.");
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Invalid choice.");
                        Console.ResetColor();
                        break;
                }
            }
            catch (DataAccessException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error updating profile: {ex.Message}");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.ResetColor();
            }
        }
    }
}