using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ChessHistory
{
    public partial class MainForm : Form
    {
        // Элементы управления
        private TabControl tabControl;
        private List<ChessMaster> currentMasters;

        // Элементы для вкладки "Шахматисты"
        private FlowLayoutPanel mastersFlowPanel;
        private ComboBox filterComboBox;
        private Label statsLabel;

        // Элементы для вкладки "Поиск"
        private TextBox searchTextBox;
        private TextBox minRatingTextBox;
        private TextBox maxRatingTextBox;
        private Panel searchResultsPanel;

        // Элементы для вкладки "Статистика"
        private Panel statsPanel;

        public MainForm()
        {
            currentMasters = DataRepository.GetChessMasters();
            InitializeForm();
            InitializeControls();
            LoadInitialData();
        }

        private void InitializeForm()
        {
            // Настройки главного окна
            this.Text = "История шахмат - Великие шахматисты";
            this.Size = new Size(1200, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Font = new Font("Segoe UI", 9);
            this.Padding = new Padding(10);
        }

        private void InitializeControls()
        {
            // Создаем TabControl
            tabControl = new TabControl
            {
                Location = new Point(10, 80),
                Size = new Size(1160, 680),
                Font = new Font("Segoe UI", 10)
            };

            // Создаем вкладки
            CreateMastersTab();
            CreateSearchTab();
            CreateStatisticsTab();

            // Создаем заголовок
            var headerPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1160, 60),
                BackColor = Color.FromArgb(44, 62, 80)
            };

            var titleLabel = new Label
            {
                Text = "♔ ИСТОРИЯ ШАХМАТ",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(20, 10),
                Size = new Size(500, 40),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var subtitleLabel = new Label
            {
                Text = "Великие шахматисты мира",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.LightGray,
                Location = new Point(22, 45),
                Size = new Size(400, 20),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Добавляем элементы на форму
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);

            this.Controls.Add(headerPanel);
            this.Controls.Add(tabControl);
        }

        private void CreateMastersTab()
        {
            var tabPage = new TabPage("Шахматисты");
            tabPage.BackColor = Color.White;
            tabPage.Padding = new Padding(10);

            // Создаем панель фильтров
            var filterPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1120, 80),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var filterLabel = new Label
            {
                Text = "Фильтр по эпохе:",
                Location = new Point(20, 25),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            filterComboBox = new ComboBox
            {
                Location = new Point(150, 22),
                Size = new Size(200, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            filterComboBox.Items.AddRange(new[] { "Все эпохи", "Классика (до 1970)", "Современность (1970-наши дни)" });
            filterComboBox.SelectedIndex = 0;

            var applyFilterButton = new Button
            {
                Text = "Применить",
                Location = new Point(370, 20),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            var resetButton = new Button
            {
                Text = "Сбросить",
                Location = new Point(480, 20),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            // Панель статистики
            var statsPanelLocal = new Panel
            {
                Location = new Point(600, 10),
                Size = new Size(500, 60),
                BackColor = Color.FromArgb(255, 255, 255),
                BorderStyle = BorderStyle.FixedSingle
            };

            statsLabel = new Label
            {
                Location = new Point(10, 10),
                Size = new Size(480, 40),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Панель для карточек шахматистов
            mastersFlowPanel = new FlowLayoutPanel
            {
                Location = new Point(10, 100),
                Size = new Size(1120, 520),
                AutoScroll = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight
            };

            // Добавляем обработчики событий
            applyFilterButton.Click += ApplyFilterButton_Click;
            resetButton.Click += ResetButton_Click;

            // Добавляем элементы на панель фильтров
            filterPanel.Controls.Add(filterLabel);
            filterPanel.Controls.Add(filterComboBox);
            filterPanel.Controls.Add(applyFilterButton);
            filterPanel.Controls.Add(resetButton);
            statsPanelLocal.Controls.Add(statsLabel);

            // Добавляем все на вкладку
            tabPage.Controls.Add(filterPanel);
            tabPage.Controls.Add(statsPanelLocal);
            tabPage.Controls.Add(mastersFlowPanel);

            tabControl.TabPages.Add(tabPage);
        }

        private void ApplyFilterButton_Click(object sender, EventArgs e)
        {
            string selectedEra = filterComboBox.SelectedItem.ToString();

            // Используем LINQ для фильтрации
            if (selectedEra == "Все эпохи")
            {
                currentMasters = DataRepository.GetChessMasters();
            }
            else if (selectedEra == "Классика (до 1970)")
            {
                currentMasters = DataRepository.GetChessMasters()
                    .Where(m => m.Era == "Классика")
                    .ToList();
            }
            else if (selectedEra == "Современность (1970-наши дни)")
            {
                currentMasters = DataRepository.GetChessMasters()
                    .Where(m => m.Era == "Современность")
                    .ToList();
            }

            UpdateMastersDisplay();
            UpdateStatistics();
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            filterComboBox.SelectedIndex = 0;
            currentMasters = DataRepository.GetChessMasters();
            UpdateMastersDisplay();
            UpdateStatistics();
        }

        private void UpdateMastersDisplay()
        {
            mastersFlowPanel.Controls.Clear();

            // Используем LINQ для сортировки по рейтингу
            var sortedMasters = currentMasters
                .OrderByDescending(m => m.Rating)
                .ToList();

            foreach (var master in sortedMasters)
            {
                var card = CreateMasterCard(master);
                mastersFlowPanel.Controls.Add(card);
            }
        }

        private Panel CreateMasterCard(ChessMaster master)
        {
            var card = new Panel
            {
                Size = new Size(340, 180),
                Margin = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            // Панель для цвета эпохи
            var eraColorPanel = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(340, 5),
                BackColor = master.Era == "Классика" ?
                    Color.FromArgb(52, 152, 219) :
                    Color.FromArgb(46, 204, 113)
            };

            // Имя шахматиста
            var nameLabel = new Label
            {
                Text = master.Name,
                Location = new Point(10, 15),
                Size = new Size(320, 25),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            // Страна и годы
            var countryLabel = new Label
            {
                Text = $"🌍 {master.Country} | 📅 {master.Years}",
                Location = new Point(10, 45),
                Size = new Size(320, 20),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            // Титул
            var titleLabel = new Label
            {
                Text = master.Title,
                Location = new Point(10, 70),
                Size = new Size(320, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(211, 84, 0)
            };

            // Рейтинг
            var ratingPanel = new Panel
            {
                Location = new Point(250, 10),
                Size = new Size(70, 25),
                BackColor = Color.FromArgb(52, 152, 219)
            };

            var ratingLabel = new Label
            {
                Text = master.Rating.ToString(),
                Location = new Point(0, 0),
                Size = new Size(70, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Достижения (первые 2)
            var achievements = master.Achievements.Count > 0 ?
                string.Join(", ", master.Achievements.Take(2)) :
                "Нет достижений";

            var achievementsLabel = new Label
            {
                Text = "🏆 " + achievements,
                Location = new Point(10, 95),
                Size = new Size(320, 40),
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(150, 150, 150)
            };

            // Эпоха
            var eraLabel = new Label
            {
                Text = master.Era,
                Location = new Point(10, 140),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 8, FontStyle.Italic),
                ForeColor = Color.FromArgb(150, 150, 150)
            };

            // Эффект при наведении
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(245, 245, 245);
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
            };

            // Клик по карточке
            card.Click += (s, e) =>
            {
                ShowMasterDetails(master);
            };

            // Добавляем элементы на карточку
            ratingPanel.Controls.Add(ratingLabel);

            card.Controls.Add(eraColorPanel);
            card.Controls.Add(nameLabel);
            card.Controls.Add(countryLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(ratingPanel);
            card.Controls.Add(achievementsLabel);
            card.Controls.Add(eraLabel);

            return card;
        }

        private void ShowMasterDetails(ChessMaster master)
        {
            var detailsForm = new Form
            {
                Text = master.Name,
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            var nameLabel = new Label
            {
                Text = master.Name,
                Location = new Point(0, 0),
                Size = new Size(440, 40),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var infoLabel = new Label
            {
                Text = $"Страна: {master.Country}\n" +
                      $"Годы: {master.Years}\n" +
                      $"Титул: {master.Title}\n" +
                      $"Рейтинг Эло: {master.Rating}\n" +
                      $"Эпоха: {master.Era}",
                Location = new Point(0, 60),
                Size = new Size(440, 100),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(80, 80, 80)
            };

            var descLabel = new Label
            {
                Text = "Описание:\n" + master.Description,
                Location = new Point(0, 170),
                Size = new Size(440, 80),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            var achievementsLabel = new Label
            {
                Text = "Достижения:",
                Location = new Point(0, 260),
                Size = new Size(440, 20),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            var closeButton = new Button
            {
                Text = "Закрыть",
                Location = new Point(350, 320),
                Size = new Size(100, 30),
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            panel.Controls.Add(nameLabel);
            panel.Controls.Add(infoLabel);
            panel.Controls.Add(descLabel);
            panel.Controls.Add(achievementsLabel);
            panel.Controls.Add(closeButton);

            // Добавляем достижения
            int yPos = 290;
            foreach (var achievement in master.Achievements)
            {
                var achLabel = new Label
                {
                    Text = "• " + achievement,
                    Location = new Point(20, yPos),
                    Size = new Size(420, 20),
                    Font = new Font("Segoe UI", 10),
                    ForeColor = Color.FromArgb(52, 152, 219)
                };
                panel.Controls.Add(achLabel);
                yPos += 25;
            }

            detailsForm.Controls.Add(panel);
            detailsForm.ShowDialog();
        }

        private void UpdateStatistics()
        {
            if (currentMasters.Count == 0)
            {
                statsLabel.Text = "Нет данных для отображения";
                return;
            }

            // Используем LINQ для статистики
            var avgRating = currentMasters.Average(m => m.Rating);
            var maxRating = currentMasters.Max(m => m.Rating);
            var minRating = currentMasters.Min(m => m.Rating);
            var topMaster = currentMasters.OrderByDescending(m => m.Rating).First();

            // Группировка по стране
            var countryStats = currentMasters
                .GroupBy(m => m.Country)
                .Select(g => new { Country = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList();

            statsLabel.Text = $"Всего: {currentMasters.Count} шахматистов\n" +
                             $"Средний рейтинг: {avgRating:F0}\n" +
                             $"Лучший: {topMaster.Name} ({maxRating})\n" +
                             $"Стран: {countryStats.Count}";
        }

        private void CreateSearchTab()
        {
            var tabPage = new TabPage("Поиск");
            tabPage.BackColor = Color.White;
            tabPage.Padding = new Padding(10);

            // Панель поиска
            var searchPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1120, 80),
                BackColor = Color.FromArgb(248, 249, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var searchLabel = new Label
            {
                Text = "Поиск:",
                Location = new Point(20, 25),
                Size = new Size(60, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            searchTextBox = new TextBox
            {
                Location = new Point(90, 22),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10)
            };

            var ratingLabel = new Label
            {
                Text = "Рейтинг:",
                Location = new Point(410, 25),
                Size = new Size(70, 25),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            minRatingTextBox = new TextBox
            {
                Location = new Point(485, 22),
                Size = new Size(80, 30),
                Text = "2500",
                Font = new Font("Segoe UI", 10)
            };

            var dashLabel = new Label
            {
                Text = "-",
                Location = new Point(570, 25),
                Size = new Size(10, 25),
                Font = new Font("Segoe UI", 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            maxRatingTextBox = new TextBox
            {
                Location = new Point(585, 22),
                Size = new Size(80, 30),
                Text = "2900",
                Font = new Font("Segoe UI", 10)
            };

            var searchButton = new Button
            {
                Text = "Найти",
                Location = new Point(680, 20),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            // Панель результатов
            searchResultsPanel = new Panel
            {
                Location = new Point(10, 100),
                Size = new Size(1120, 520),
                AutoScroll = true
            };

            // Обработчик поиска
            searchButton.Click += SearchButton_Click;

            // Добавляем элементы
            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(ratingLabel);
            searchPanel.Controls.Add(minRatingTextBox);
            searchPanel.Controls.Add(dashLabel);
            searchPanel.Controls.Add(maxRatingTextBox);
            searchPanel.Controls.Add(searchButton);

            tabPage.Controls.Add(searchPanel);
            tabPage.Controls.Add(searchResultsPanel);

            tabControl.TabPages.Add(tabPage);
        }

        private void SearchButton_Click(object sender, EventArgs e)
        {
            searchResultsPanel.Controls.Clear();

            List<ChessMaster> results;

            // Поиск по тексту
            if (!string.IsNullOrWhiteSpace(searchTextBox.Text))
            {
                results = DataRepository.SearchMasters(searchTextBox.Text);
            }
            else
            {
                results = DataRepository.GetChessMasters();
            }

            // Фильтрация по рейтингу
            if (int.TryParse(minRatingTextBox.Text, out int minRating) &&
                int.TryParse(maxRatingTextBox.Text, out int maxRating))
            {
                results = results
                    .Where(m => m.Rating >= minRating && m.Rating <= maxRating)
                    .ToList();
            }

            if (results.Count == 0)
            {
                var noResultsLabel = new Label
                {
                    Text = "По вашему запросу ничего не найдено",
                    Location = new Point(50, 50),
                    Size = new Size(400, 30),
                    Font = new Font("Segoe UI", 14),
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                searchResultsPanel.Controls.Add(noResultsLabel);
            }
            else
            {
                var resultsLabel = new Label
                {
                    Text = $"Найдено результатов: {results.Count}",
                    Location = new Point(10, 10),
                    Size = new Size(400, 30),
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    ForeColor = Color.FromArgb(44, 62, 80)
                };
                searchResultsPanel.Controls.Add(resultsLabel);

                int yPos = 50;
                foreach (var master in results)
                {
                    var resultCard = CreateSearchResultCard(master, yPos);
                    searchResultsPanel.Controls.Add(resultCard);
                    yPos += 80;
                }
            }
        }

        private Panel CreateSearchResultCard(ChessMaster master, int yPos)
        {
            var card = new Panel
            {
                Location = new Point(10, yPos),
                Size = new Size(1080, 70),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Hand
            };

            var nameLabel = new Label
            {
                Text = master.Name,
                Location = new Point(10, 10),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            var infoLabel = new Label
            {
                Text = $"{master.Country} | {master.Title} | Рейтинг: {master.Rating}",
                Location = new Point(10, 40),
                Size = new Size(500, 20),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 100)
            };

            var eraLabel = new Label
            {
                Text = master.Era,
                Location = new Point(900, 25),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.FromArgb(150, 150, 150),
                TextAlign = ContentAlignment.MiddleRight
            };

            // Клик по карточке
            card.Click += (s, ev) => ShowMasterDetails(master);

            card.Controls.Add(nameLabel);
            card.Controls.Add(infoLabel);
            card.Controls.Add(eraLabel);

            return card;
        }

        private void CreateStatisticsTab()
        {
            var tabPage = new TabPage("Статистика");
            tabPage.BackColor = Color.White;
            tabPage.Padding = new Padding(10);

            statsPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1120, 620),
                AutoScroll = true
            };

            UpdateStatsPanel();

            tabPage.Controls.Add(statsPanel);
            tabControl.TabPages.Add(tabPage);
        }

        private void UpdateStatsPanel()
        {
            statsPanel.Controls.Clear();

            var allMasters = DataRepository.GetChessMasters();

            int yPos = 10;

            // Заголовок
            var titleLabel = new Label
            {
                Text = "Общая статистика",
                Location = new Point(10, yPos),
                Size = new Size(400, 40),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            statsPanel.Controls.Add(titleLabel);
            yPos += 50;

            // Основная статистика
            var totalMasters = allMasters.Count;
            var avgRating = allMasters.Average(m => m.Rating);
            var maxRating = allMasters.Max(m => m.Rating);
            var minRating = allMasters.Min(m => m.Rating);
            var totalRating = allMasters.Sum(m => m.Rating);

            var statsText = $"Всего шахматистов в базе: {totalMasters}\n" +
                           $"Суммарный рейтинг: {totalRating}\n" +
                           $"Средний рейтинг: {avgRating:F2}\n" +
                           $"Максимальный рейтинг: {maxRating}\n" +
                           $"Минимальный рейтинг: {minRating}\n";

            var statsLabel = new Label
            {
                Text = statsText,
                Location = new Point(20, yPos),
                Size = new Size(500, 120),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(80, 80, 80)
            };
            statsPanel.Controls.Add(statsLabel);
            yPos += 130;

            // Топ-5 по рейтингу
            var top5Label = new Label
            {
                Text = "Топ-5 шахматистов по рейтингу:",
                Location = new Point(10, yPos),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            statsPanel.Controls.Add(top5Label);
            yPos += 40;

            var top5 = DataRepository.GetTopRatedMasters(5);
            for (int i = 0; i < top5.Count; i++)
            {
                var master = top5[i];
                var rankLabel = new Label
                {
                    Text = $"{i + 1}. {master.Name} - {master.Rating} ({master.Country})",
                    Location = new Point(30, yPos),
                    Size = new Size(600, 25),
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.FromArgb(52, 152, 219)
                };
                statsPanel.Controls.Add(rankLabel);
                yPos += 30;
            }

            yPos += 20;

            // Распределение по эпохам
            var eraLabel = new Label
            {
                Text = "Распределение по эпохам:",
                Location = new Point(10, yPos),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            statsPanel.Controls.Add(eraLabel);
            yPos += 40;

            var eraGroups = allMasters
                .GroupBy(m => m.Era)
                .Select(g => new { Era = g.Key, Count = g.Count(), AvgRating = g.Average(m => m.Rating) })
                .OrderByDescending(g => g.Count)
                .ToList();

            foreach (var group in eraGroups)
            {
                var eraInfo = new Label
                {
                    Text = $"Эпоха '{group.Era}': {group.Count} чел., средний рейтинг {group.AvgRating:F0}",
                    Location = new Point(30, yPos),
                    Size = new Size(600, 25),
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.FromArgb(100, 100, 100)
                };
                statsPanel.Controls.Add(eraInfo);
                yPos += 30;
            }

            yPos += 20;

            // Распределение по странам
            var countryLabel = new Label
            {
                Text = "Распределение по странам:",
                Location = new Point(10, yPos),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            statsPanel.Controls.Add(countryLabel);
            yPos += 40;

            var countryStats = DataRepository.GetMastersByCountryStats()
                .OrderByDescending(kv => kv.Value)
                .ToList();

            foreach (var stat in countryStats)
            {
                var countryInfo = new Label
                {
                    Text = $"{stat.Key}: {stat.Value} шахматист(ов)",
                    Location = new Point(30, yPos),
                    Size = new Size(300, 25),
                    Font = new Font("Segoe UI", 11),
                    ForeColor = Color.FromArgb(150, 150, 150)
                };
                statsPanel.Controls.Add(countryInfo);
                yPos += 25;
            }

            yPos += 20;

            // Шахматисты с максимальным рейтингом
            var maxRatingLabel = new Label
            {
                Text = "Шахматисты с максимальным рейтингом:",
                Location = new Point(10, yPos),
                Size = new Size(400, 30),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            statsPanel.Controls.Add(maxRatingLabel);
            yPos += 40;

            var maxRatingMasters = DataRepository.GetMastersWithHighestRating();
            foreach (var master in maxRatingMasters)
            {
                var maxMasterLabel = new Label
                {
                    Text = $"{master.Name} - {master.Rating} ({master.Country})",
                    Location = new Point(30, yPos),
                    Size = new Size(600, 25),
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = Color.FromArgb(46, 204, 113)
                };
                statsPanel.Controls.Add(maxMasterLabel);
                yPos += 30;
            }
        }

        private void LoadInitialData()
        {
            UpdateMastersDisplay();
            UpdateStatistics();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(278, 244);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);

        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}