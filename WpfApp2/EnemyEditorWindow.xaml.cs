using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Globalization;

namespace WpfApp2
{
    public partial class EnemyEditorWindow : Window
    {
        private List<EnemyIcon> enemyIcons = new List<EnemyIcon>();
        private CEnemyTemplateList enemyList = new CEnemyTemplateList();

        private string selectedIconName = "";
        private string selectedIconPath = "";
        private readonly string jsonFilePath;
        private readonly string iconsFolderPath;

        public EnemyEditorWindow()
        {
            InitializeComponent();

            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            jsonFilePath = Path.Combine(appFolder, "enemies.json");
            iconsFolderPath = Path.Combine(appFolder, "Icons");

            if (!Directory.Exists(iconsFolderPath))
            {
                Directory.CreateDirectory(iconsFolderPath);
            }

            if (!File.Exists(jsonFilePath))
            {
                File.WriteAllText(jsonFilePath, "[]");
            }

            LoadIconsFromFolder(iconsFolderPath);
            enemyList.LoadFromJson(jsonFilePath);
            RefreshEnemiesList();
            UpdateExtraFields();
        }

        private double ParseDoubleFlexible(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            text = text.Trim().Replace('.', ',');

            return double.Parse(text, CultureInfo.GetCultureInfo("ru-RU"));
        }
        public void LoadIconsFromFolder(string path)
        {
            enemyIcons.Clear();
            IconsListBox.Items.Clear();

            if (!Directory.Exists(path))
            {
                return;
            }

            string[] files = Directory.GetFiles(path, "*.png");

            foreach (string file in files)
            {
                enemyIcons.Add(new EnemyIcon
                {
                    Name = Path.GetFileName(file),
                    ImagePath = file
                });
            }

            foreach (EnemyIcon icon in enemyIcons)
            {
                Image image = new Image()
                {
                    Source = new BitmapImage(new Uri(icon.ImagePath)),
                    Width = 64,
                    Height = 64,
                    Stretch = System.Windows.Media.Stretch.Uniform,
                    Margin = new Thickness(5)
                };

                IconsListBox.Items.Add(image);
            }
        }

        private void LoadIconsFolderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "PNG files (*.png)|*.png";
            dlg.Title = "Выберите любую иконку из папки";
            dlg.Multiselect = false;

            if (dlg.ShowDialog() == true)
            {
                string folderPath = Path.GetDirectoryName(dlg.FileName);

                if (folderPath != null)
                {
                    if (folderPath != iconsFolderPath)
                    {
                        string[] files = Directory.GetFiles(folderPath, "*.png");

                        foreach (string file in files)
                        {
                            string destPath = Path.Combine(iconsFolderPath, Path.GetFileName(file));
                            File.Copy(file, destPath, true);
                        }
                    }

                    LoadIconsFromFolder(iconsFolderPath);
                }
            }
        }

        private void IconsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ListBox iconHolder = sender as ListBox;

            if (iconHolder != null && iconHolder.SelectedItem is Image selectedImage && selectedImage.Source != null)
            {
                string fullPath = selectedImage.Source.ToString();
                string iconName = Path.GetFileName(fullPath);

                selectedIconName = iconName;
                selectedIconPath = fullPath;

                SelectedIconLabel.Content = iconName;
                MainEnemyIcon.Source = new BitmapImage(new Uri(fullPath));
            }
        }

        private void EnemyTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateExtraFields();
        }

        private void UpdateExtraFields()
        {
            if (ExtraParam1Label == null || ExtraParam2Label == null ||
                ExtraParam1TextBox == null || ExtraParam2TextBox == null ||
                EnemyTypeComboBox == null)
            {
                return;
            }

            ComboBoxItem selectedItem = EnemyTypeComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null)
            {
                return;
            }

            string selectedType = selectedItem.Content.ToString();

            if (selectedType == "Обычный")
            {
                ExtraParam1Label.Text = "Доп. параметр 1:";
                ExtraParam2Label.Text = "Доп. параметр 2:";
                ExtraParam1TextBox.IsEnabled = false;
                ExtraParam2TextBox.IsEnabled = false;
                ExtraParam1TextBox.Text = "";
                ExtraParam2TextBox.Text = "";
            }
            else if (selectedType == "Бронированный")
            {
                ExtraParam1Label.Text = "Броня (%):";
                ExtraParam2Label.Text = "Доп. параметр 2:";
                ExtraParam1TextBox.IsEnabled = true;
                ExtraParam2TextBox.IsEnabled = false;
                ExtraParam1TextBox.Text = "25";
                ExtraParam2TextBox.Text = "";
            }
            else if (selectedType == "Укорачивающийся")
            {
                ExtraParam1Label.Text = "Уменьшение (% от 0 до 1):";
                ExtraParam2Label.Text = "Доп. параметр 2:";
                ExtraParam1TextBox.IsEnabled = true;
                ExtraParam2TextBox.IsEnabled = false;
                ExtraParam1TextBox.Text = "0,1";
                ExtraParam2TextBox.Text = "";
            }
            else if (selectedType == "Лечащийся")
            {
                ExtraParam1Label.Text = "Шанс лечения (0..1):";
                ExtraParam2Label.Text = "Лечение (% от 0 до 1):";
                ExtraParam1TextBox.IsEnabled = true;
                ExtraParam2TextBox.IsEnabled = true;
                ExtraParam1TextBox.Text = "0,2";
                ExtraParam2TextBox.Text = "0,1";
            }
        }
        private void AddEnemyButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = NameTextBox.Text.Trim();
                int baseLife = int.Parse(BaseLifeTextBox.Text.Trim());
                double lifeModifier = ParseDoubleFlexible(LifeModifierTextBox.Text.Trim());
                int baseGold = int.Parse(BaseGoldTextBox.Text.Trim());
                double goldModifier = ParseDoubleFlexible(GoldModifierTextBox.Text.Trim());
                double spawnChance = ParseDoubleFlexible(SpawnChanceTextBox.Text.Trim());

                if (name == "")
                {
                    MessageBox.Show("Введите название противника.");
                    return;
                }

                if (selectedIconName == "")
                {
                    MessageBox.Show("Выберите иконку противника.");
                    return;
                }

                ComboBoxItem selectedItem = EnemyTypeComboBox.SelectedItem as ComboBoxItem;
                if (selectedItem == null)
                {
                    MessageBox.Show("Выберите тип противника.");
                    return;
                }

                string selectedType = selectedItem.Content.ToString();
                CEnemyTemplate enemy;

                if (selectedType == "Бронированный")
                {
                    double armor = ParseDoubleFlexible(ExtraParam1TextBox.Text.Trim());

                    enemy = new CArmoredEnemyTemplate(
                        name,
                        selectedIconName,
                        baseLife,
                        lifeModifier,
                        baseGold,
                        goldModifier,
                        spawnChance,
                        armor
                    );
                }
                else if (selectedType == "Укорачивающийся")
                {
                    double shrinkPercent = ParseDoubleFlexible(ExtraParam1TextBox.Text.Trim());

                    enemy = new CShortEnemyTemplate(
                        name,
                        selectedIconName,
                        baseLife,
                        lifeModifier,
                        baseGold,
                        goldModifier,
                        spawnChance,
                        shrinkPercent
                    );
                }
                else if (selectedType == "Лечащийся")
                {
                    double healChance = ParseDoubleFlexible(ExtraParam1TextBox.Text.Trim());
                    double healPercent = ParseDoubleFlexible(ExtraParam2TextBox.Text.Trim());

                    enemy = new CHealerEnemyTemplate(
                        name,
                        selectedIconName,
                        baseLife,
                        lifeModifier,
                        baseGold,
                        goldModifier,
                        spawnChance,
                        healChance,
                        healPercent
                    );
                }
                else
                {
                    enemy = new CNormalEnemyTemplate(
                        name,
                        selectedIconName,
                        baseLife,
                        lifeModifier,
                        baseGold,
                        goldModifier,
                        spawnChance
                    );
                }

                enemyList.AddEnemy(enemy);
                RefreshEnemiesList();
                ClearInputFields();
            }
            catch
            {
                MessageBox.Show("Проверьте правильность заполнения полей.");
            }
        }
        private void DeleteEnemyButton_Click(object sender, RoutedEventArgs e)
        {
            int selectedIndex = EnemiesListBox.SelectedIndex;

            if (selectedIndex >= 0)
            {
                enemyList.RemoveEnemyAt(selectedIndex);
                RefreshEnemiesList();
                ClearInputFields();
            }
            else
            {
                MessageBox.Show("Выберите противника для удаления.");
            }
        }

        private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.SaveToJson(jsonFilePath);
            MessageBox.Show("Список противников сохранен.");
        }

        private void LoadJsonButton_Click(object sender, RoutedEventArgs e)
        {
            enemyList.LoadFromJson(jsonFilePath);
            RefreshEnemiesList();
            MessageBox.Show("Список противников загружен.");
        }

        private void RefreshEnemiesList()
        {
            EnemiesListBox.Items.Clear();

            foreach (CEnemyTemplate enemy in enemyList.GetEnemies())
            {
                EnemiesListBox.Items.Add(enemy.ToString());
            }
        }

        private void ClearInputFields()
        {
            NameTextBox.Text = "";
            BaseLifeTextBox.Text = "";
            LifeModifierTextBox.Text = "";
            BaseGoldTextBox.Text = "";
            GoldModifierTextBox.Text = "";
            SpawnChanceTextBox.Text = "";

            selectedIconName = "";
            selectedIconPath = "";
            SelectedIconLabel.Content = "Не выбрана";
            MainEnemyIcon.Source = null;
            IconsListBox.SelectedItem = null;

            EnemyTypeComboBox.SelectedIndex = 0;
            UpdateExtraFields();
        }

        private void EnemiesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int selectedIndex = EnemiesListBox.SelectedIndex;

            if (selectedIndex < 0 || selectedIndex >= enemyList.GetEnemies().Count)
            {
                return;
            }

            CEnemyTemplate enemy = enemyList.GetEnemies()[selectedIndex];

            NameTextBox.Text = enemy.Name;
            BaseLifeTextBox.Text = enemy.BaseLife.ToString();
            LifeModifierTextBox.Text = enemy.LifeModifier.ToString();
            BaseGoldTextBox.Text = enemy.BaseGold.ToString();
            GoldModifierTextBox.Text = enemy.GoldModifier.ToString();
            SpawnChanceTextBox.Text = enemy.SpawnChance.ToString();

            SelectedIconLabel.Content = enemy.IconName;

            EnemyIcon foundIcon = enemyIcons.Find(icon => icon.Name == enemy.IconName);

            if (foundIcon != null && File.Exists(foundIcon.ImagePath))
            {
                MainEnemyIcon.Source = new BitmapImage(new Uri(foundIcon.ImagePath));
                selectedIconName = foundIcon.Name;
                selectedIconPath = foundIcon.ImagePath;
            }
            else
            {
                MainEnemyIcon.Source = null;
                selectedIconName = enemy.IconName;
            }

            if (enemy is CArmoredEnemyTemplate armored)
            {
                EnemyTypeComboBox.SelectedIndex = 1;
                UpdateExtraFields();
                ExtraParam1TextBox.Text = armored.Armor.ToString();
            }
            else if (enemy is CShortEnemyTemplate shortEnemy)
            {
                EnemyTypeComboBox.SelectedIndex = 2;
                UpdateExtraFields();
                ExtraParam1TextBox.Text = shortEnemy.ShrinkPercent.ToString();
            }
            else if (enemy is CHealerEnemyTemplate healer)
            {
                EnemyTypeComboBox.SelectedIndex = 3;
                UpdateExtraFields();
                ExtraParam1TextBox.Text = healer.HealChance.ToString();
                ExtraParam2TextBox.Text = healer.HealPercent.ToString();
            }
            else
            {
                EnemyTypeComboBox.SelectedIndex = 0;
                UpdateExtraFields();
            }
        }
    }
}