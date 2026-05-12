using Game.Models;
using Game.Repositories;
using Game.Data;
using Game.Exceptions;

namespace Game.Services.Interact
{
    public class UserInteract
    {
        private readonly UserRepository _userRepository;
        public UserInteract(UserRepository userRepository)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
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
}