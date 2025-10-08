using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChampuridzeDemo
{
    /// <summary>
    /// Interaction logic for Admin.xaml
    /// </summary>
    public partial class Admin : Window
    {
        public Admin()
        {
            InitializeComponent();
            LoadUsers();
        }

        private async void LoadUsers()
        {
            using (var context = new ChampuridzeDemoEntities())
            {
                var users = await context.Users.ToListAsync();
                Users.ItemsSource = users;
            }

        }


        private async void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            var newUserWindow = new AddUserWindow();
            if (newUserWindow.ShowDialog() == true && newUserWindow.NewUser != null)
            {
                var newUser = newUserWindow.NewUser;

                using (var context = new ChampuridzeDemoEntities())
                {
                    if (await context.Users.AnyAsync(u => u.username == newUser.username))
                    {
                        MessageBox.Show("Пользователь с таким именем уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }
                    else
                    {
                        try
                        {
                            context.Users.Add(newUser);
                            await context.SaveChangesAsync();
                        }
                        catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
                        {
                            MessageBox.Show($"Ошибка при сохранении данных: {ex.InnerException?.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                        LoadUsers();
                        MessageBox.Show("Пользователь успешно добавлен}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    }

                }
            }
            else
            {
                MessageBox.Show("Добавление пользователя отменено.", "Отмена", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnDelit_Click(object sender, RoutedEventArgs e)
        {
            if (Users.SelectedItem is Users selectedUser)
            {
                using (var context = new ChampuridzeDemoEntities())
                {
                    var userToDelete = context.Users.FirstOrDefault(u  => u.id == selectedUser.id);
                    if (userToDelete != null)
                    {
                        context.Users.Remove(userToDelete);
                        context.SaveChanges();

                        Users.ItemsSource = context.Users.ToList();

                    }
                    else
                    {
                        MessageBox.Show("Пользователи не найден в базе данных.");
                    }
                }
            }
        }

        private void BtnSaveChanges_Click(object sender, RoutedEventArgs e)
        {

        }

       
        private void BtnUnlock_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

