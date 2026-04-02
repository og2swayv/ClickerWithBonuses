using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using Path = System.IO.Path;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        private Player player;
        private EnemyRepository enemyRepository;
        private IEnemy currentEnemy;
        private int encounterNumber;

        private string iconsFolderPath;
        private string jsonFilePath;
        private string saveFilePath;
        private readonly Random sphereRandom = new Random();
        private GameController controller;
        private CCollectableController collectableController;
        private CPlayerClickStats clickStats;
        private DispatcherTimer timer;

        private readonly ISaveList<GameSave> playerSaver = new PlayerSaver();

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
        }

        private void InitializeGame()
        {
            string appFolder = AppDomain.CurrentDomain.BaseDirectory;
            iconsFolderPath = Path.Combine(appFolder, "Icons");
            jsonFilePath = Path.Combine(appFolder, "enemies.json");
            saveFilePath = Path.Combine(appFolder, "savegame.json");

            if (!Directory.Exists(iconsFolderPath))
            {
                Directory.CreateDirectory(iconsFolderPath);
            }

            if (!File.Exists(jsonFilePath))
            {
                File.WriteAllText(jsonFilePath, "[]");
            }

            LoadGameProgress();

            enemyRepository = new EnemyRepository();
            enemyRepository.LoadFromJson(jsonFilePath);

            controller = new GameController(player, enemyRepository, encounterNumber);
            SubscribeToGameController(controller);

            clickStats = new CPlayerClickStats();

            double sceneWidth = GameCanvas.Width > 0 ? GameCanvas.Width : 700;
            double sceneHeight = GameCanvas.Height > 0 ? GameCanvas.Height : 400;

            collectableController = new CCollectableController(
             new Size(sceneWidth, sceneHeight));

            SubscribeToCollectableController(collectableController);

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100);
            timer.Tick += Timer_Tick;
            timer.Start();

            if (enemyRepository.Count == 0)
            {
                currentEnemy = null;
                AttackButton.IsEnabled = false;
                StatusTextBlock.Text = "Шаблоны противников не найдены. Откройте редактор и сохраните хотя бы одного противника.";
                UpdateUI();
                return;
            }

            AttackButton.IsEnabled = true;
            controller.SpawnEnemy();
            UpdateUI();
        }

        private void SubscribeToGameController(GameController gameController)
        {
            if (gameController == null)
            {
                return;
            }

            gameController.EnemySpawned += OnEnemySpawned;
            gameController.EnemyRemoved += OnEnemyRemoved;
            gameController.EnemyDamaged += OnEnemyDamaged;
            gameController.LogMessageAdded += OnLogMessageAdded;
        }

        private void SubscribeToCollectableController(CCollectableController objectController)
        {
            if (objectController == null)
            {
                return;
            }

            objectController.CollectableSpawned += OnCollectableSpawned;
            objectController.CollectableRemoved += OnCollectableRemoved;
            objectController.LogMessageAdded += OnCollectableLogMessageAdded;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (clickStats != null)
            {
                clickStats.Update(0.1);
            }

            if (collectableController != null)
            {
                collectableController.Update(0.1);
            }

            if (clickStats != null && clickStats.CanClick())
            {
                if (StatusTextBlock.Text == "Клик еще на перезарядке.")
                {
                    StatusTextBlock.Text = "Можно атаковать.";
                }
            }

            UpdatePlayerDisplay();
        }

        private void LoadGameProgress()
        {
            try
            {
                GameSave save = playerSaver.Load(saveFilePath);

                player = new Player(
                    new BigNumber(save.Gold),
                    new BigNumber(save.Damage),
                    new BigNumber(save.UpgradeCost),
                    save.Level
                );

                encounterNumber = save.EncounterNumber;

                if (encounterNumber < 1)
                {
                    encounterNumber = 1;
                }
            }
            catch
            {
                player = new Player();
                encounterNumber = 1;
            }
        }

        private void SaveGameProgress()
        {
            try
            {
                if (controller != null && controller.Player != null)
                {
                    player = controller.Player;
                    encounterNumber = controller.EncounterNumber;
                }

                GameSave save = new GameSave
                {
                    Gold = player.Gold.ToString(),
                    Damage = player.Damage.ToString(),
                    UpgradeCost = player.UpgradeCost.ToString(),
                    Level = player.Level,
                    EncounterNumber = encounterNumber
                };

                playerSaver.Save(save, saveFilePath);
            }
            catch
            {
            }
        }

        private void OnEnemySpawned(object sender, GameEventArgs e)
        {
            currentEnemy = e.Enemy;

            if (controller != null)
            {
                encounterNumber = controller.EncounterNumber;
            }

            UpdateEnemyDisplay();
            UpdatePlayerDisplay();
        }

        private void OnEnemyRemoved(object sender, GameEventArgs e)
        {
            currentEnemy = null;

            if (controller != null && controller.Player != null)
            {
                player = controller.Player;
            }

            if (collectableController != null)
            {
                collectableController.SpawnRandomCollectable();

                if (sphereRandom.Next(100) < 35)
                {
                    collectableController.SpawnRandomCollectable();
                }
            }

            UpdateEnemyDisplay();
            UpdatePlayerDisplay();
            SaveGameProgress();
        }

        private void OnEnemyDamaged(object sender, GameEventArgs e)
        {
            currentEnemy = e.Enemy;

            if (controller != null && controller.Player != null)
            {
                player = controller.Player;
            }

            UpdateEnemyDisplay();
            UpdatePlayerDisplay();
            SaveGameProgress();
        }

        private void OnLogMessageAdded(object sender, GameEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(e.Message))
            {
                MessageLogListBox.Items.Insert(0, e.Message);
            }
        }

        private void OnCollectableLogMessageAdded(string message)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageLogListBox.Items.Insert(0, message);
            }
        }

        private void OnCollectableSpawned(CCollectable collectable, string message)
        {
            if (collectable == null)
            {
                return;
            }

            Ellipse ellipse = collectable.Sprite;
            ellipse.MouseLeftButtonDown += Collectable_MouseLeftButtonDown;

            if (!GameCanvas.Children.Contains(ellipse))
            {
                GameCanvas.Children.Add(ellipse);
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageLogListBox.Items.Insert(0, message);
            }
        }

        private void OnCollectableRemoved(CCollectable collectable, string message)
        {
            if (collectable != null && collectable.Sprite != null)
            {
                collectable.Sprite.MouseLeftButtonDown -= Collectable_MouseLeftButtonDown;
                GameCanvas.Children.Remove(collectable.Sprite);
            }

            if (!string.IsNullOrWhiteSpace(message))
            {
                MessageLogListBox.Items.Insert(0, message);
            }

            SaveGameProgress();
        }

        private void Collectable_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!(sender is Ellipse ellipse))
            {
                return;
            }

            if (!(ellipse.Tag is CCollectable collectable))
            {
                return;
            }

            Point mousePosition = e.GetPosition(GameCanvas);

            bool clicked = collectableController.HandleClick(
                collectable,
                mousePosition,
                clickStats,
                player);

            if (clicked)
            {
                UpdatePlayerDisplay();
            }

            e.Handled = true;
        }

        private void UpdateEnemyDisplay()
        {
            if (currentEnemy == null)
            {
                EnemyNameTextBlock.Text = "Нет противника";
                EnemyLifeTextBlock.Text = "0";
                EnemyRewardTextBlock.Text = "0";
                EnemyImage.Source = null;
                WaveTextBlock.Text = encounterNumber.ToString();
                return;
            }

            EnemyNameTextBlock.Text = currentEnemy.Name;
            EnemyLifeTextBlock.Text = currentEnemy.CurrentLife.ToString();
            EnemyRewardTextBlock.Text = currentEnemy.Gold.ToString();
            WaveTextBlock.Text = encounterNumber.ToString();

            string fullImagePath = Path.Combine(iconsFolderPath, currentEnemy.IconName);

            if (File.Exists(fullImagePath))
            {
                EnemyImage.Source = new BitmapImage(new Uri(fullImagePath));
            }
            else
            {
                EnemyImage.Source = null;
            }
        }

        private void UpdatePlayerDisplay()
        {
            if (controller != null && controller.Player != null)
            {
                player = controller.Player;
            }

            GoldTextBlock.Text = player.Gold.ToString();
            DamageTextBlock.Text = player.Damage.ToString();
            LevelTextBlock.Text = player.Level.ToString();
            UpgradeCostTextBlock.Text = player.UpgradeCost.ToString();

            if (clickStats != null)
            {
                CooldownUpgradeCostTextBlock.Text = clickStats.CooldownUpgradeCost.ToString();
            }

            if (collectableController != null)
            {
                PointsTextBlock.Text = collectableController.Points.ToString("0.##");
            }
        }

        private void UpdateUI()
        {
            UpdatePlayerDisplay();
            UpdateEnemyDisplay();
        }

        private void AttackButton_Click(object sender, RoutedEventArgs e)
        {
            if (controller == null)
            {
                StatusTextBlock.Text = "Контроллер не инициализирован.";
                return;
            }

            if (currentEnemy == null)
            {
                StatusTextBlock.Text = "Противник отсутствует.";
                return;
            }

            if (clickStats != null && !clickStats.CanClick())
            {
                StatusTextBlock.Text = "Клик еще на перезарядке.";
                return;
            }

            controller.AttackEnemy(clickStats);

            if (clickStats != null)
            {
                clickStats.RegisterClick();
            }

            StatusTextBlock.Text = "Атака выполнена.";
            UpdateUI();
            SaveGameProgress();
        }

        private void UpgradeButton_Click(object sender, RoutedEventArgs e)
        {
            if (controller == null)
            {
                return;
            }

            bool success = controller.UpgradeDamage();

            StatusTextBlock.Text = success
                ? "Урон улучшен."
                : "Недостаточно золота для улучшения урона.";

            UpdatePlayerDisplay();
            SaveGameProgress();
        }

        private void UpgradeCooldownButton_Click(object sender, RoutedEventArgs e)
        {
            if (clickStats == null || player == null)
            {
                return;
            }

            bool success = clickStats.TryUpgradeCooldown(player);

            StatusTextBlock.Text = success
                ? "Перезарядка улучшена."
                : "Недостаточно золота для улучшения перезарядки.";

            UpdatePlayerDisplay();
            SaveGameProgress();
        }

        private void OpenEditorButton_Click(object sender, RoutedEventArgs e)
        {
            EnemyEditorWindow editorWindow = new EnemyEditorWindow();
            editorWindow.Owner = this;
            editorWindow.ShowDialog();
        }

        private void ReloadTemplatesButton_Click(object sender, RoutedEventArgs e)
        {
            enemyRepository = new EnemyRepository();
            enemyRepository.LoadFromJson(jsonFilePath);

            if (enemyRepository.Count == 0)
            {
                currentEnemy = null;
                AttackButton.IsEnabled = false;
                StatusTextBlock.Text = "Шаблоны противников не найдены.";
                UpdateUI();
                return;
            }

            controller = new GameController(player, enemyRepository, encounterNumber);
            SubscribeToGameController(controller);

            AttackButton.IsEnabled = true;

            currentEnemy = null;
            controller.SpawnEnemyWithoutIncreasingWave();

            StatusTextBlock.Text = "Шаблоны противников перезагружены.";
            UpdateUI();
            SaveGameProgress();
        }

        protected override void OnClosed(EventArgs e)
        {
            if (timer != null)
            {
                timer.Stop();
            }

            SaveGameProgress();
            base.OnClosed(e);
        }
    }
}