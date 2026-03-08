using Catalyst;
using Mosaik.Core;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Net.Http;
using System.Diagnostics;

namespace ShadowLarkMythos
{
    public partial class MainWindow : Window
    {
        private StoryWeaver? weaver;
        private AnagramGenerator anagramGenerator;

        private bool isProcessing = false;
        
        // Reference to the splash window for status updates
        public SplashWindow? SplashRef { get; set; }
        
        public MainWindow()
        {
            InitializeComponent();
            anagramGenerator = new AnagramGenerator();
            this.Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Give the UI thread a moment to finish rendering the BootOverlay before heavy work begins.
            await Task.Delay(150);
            _ = InitializeModelsAsync();
        }

        // ═══════════════ CUSTOM TITLE BAR HANDLERS ═══════════════
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private const string CURRENT_VERSION = "1.0.0.1";
        private const string VERSION_URL = "https://www.codefoxsoft.com/versions/shadowlarkoracle.txt";
        private const string UPDATE_URL = "https://www.codefoxsoft.com/shadowlarkoracle.html";

        private async Task InitializeModelsAsync()
        {
            try
            {
                StatusTextBlock.Text = "Loading Lexicons & Occult Mathematics...";
                
                // Start version check in parallel with model loading
                _ = CheckVersionAsync();

                var sw = System.Diagnostics.Stopwatch.StartNew();

                await Task.Run(async () => {
                    // Update splash status
                    Dispatcher.BeginInvoke(new Action(() => SplashRef?.UpdateStatus("Invoking the Ancient Anagrams...")));
                    await anagramGenerator.InitializeAsync();

                    Dispatcher.BeginInvoke(new Action(() => SplashRef?.UpdateStatus("Summoning NLP Probabilistic Clouds...")));
                    try
                    {
                        string modelPath = Path.Combine(AppContext.BaseDirectory, "catalyst-models");
                        Storage.Current = new DiskStorage(modelPath);
                        Catalyst.Models.English.Register();
                        var nlp = await Pipeline.ForAsync(Mosaik.Core.Language.English);
                        Dispatcher.BeginInvoke(new Action(() => SplashRef?.UpdateStatus("Awakening the StoryWeaver...")));
                        weaver = new StoryWeaver(nlp);
                    }
                    catch (Exception nlpEx)
                    {
                        // NLP pipeline failure is non-fatal — anagrams and definitions still work.
                        // StoryWeaver will be initialized with a null pipeline, gracefully degrading.
                        Dispatcher.BeginInvoke(new Action(() => StatusTextBlock.Text = "NLP cloud offline. Anagrams active."));
                        weaver = new StoryWeaver(null);
                    }
                });

                sw.Stop();
                long elapsed = sw.ElapsedMilliseconds;
                if (elapsed < 1500)
                {
                    await Task.Delay((int)(1500 - elapsed));
                }

                if (SplashRef != null)
                {
                    SplashRef.UpdateStatus("Connecting to Source Consciousness...");
                    await Task.Delay(1200); // Give user enough time to actually read the final text
                }

                StatusTextBlock.Text = "The ether is ready.";
                
                // Close the splash window  
                SplashRef?.FadeOutAndClose();
                SplashRef = null;

                MystifyButton.IsEnabled = true;
                    
                // Auto-trigger search for the default word "shadowlark"
                if (InputTextBox.Text == "shadowlark")
                {
                    MystifyButton_Click(this, new RoutedEventArgs());
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = "Init shattered: " + ex.Message;
                SplashRef?.UpdateStatus("VOID RIFT: " + ex.Message);
                MystifyButton.IsEnabled = false;
            }
        }

        // Allow Enter key to trigger Mystify
        private void InputTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && MystifyButton.IsEnabled)
                MystifyButton_Click(sender, new RoutedEventArgs());
        }

        private async void MystifyButton_Click(object sender, RoutedEventArgs e)
        {
            // weaver can be null if NLP pipeline failed to load — we still want anagrams and panel 2
            string input = InputTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input)) return;

            // ── DETECT: Single word vs. sentence ──────────────────────────────────────────
            // WORD MODE   → single word, no spaces: show anagram list (left) + translation (center)
            // SENTENCE MODE → question with spaces: show anagram list (left) + Tarot card (right)
            //                 The center translation pane is NOT shown in sentence mode because
            //                 the Tarot reading IS the answer — word-by-word glossary isn't needed.
            bool isSentence = input.Contains(' ');

            // UI reset
            MystifyButton.IsEnabled = false;
            TarotBorder.Visibility = Visibility.Collapsed;
            TarotBorder.Opacity = 0;
            isProcessing = true;
            // Clear previous results safely
            AnagramListBox.SelectedIndex = -1;
            TranslationListBox.SelectedIndex = -1;
            AnagramListBox.ItemsSource = null;
            TranslationListBox.ItemsSource = null;
            
            AnagramCountText.Text = "";
            LoadingText.Visibility = Visibility.Visible;
            NumerologyHeaderPanel.Visibility = Visibility.Collapsed;

            if (TaskbarItemInfo != null)
                TaskbarItemInfo.ProgressState = System.Windows.Shell.TaskbarItemProgressState.Indeterminate;

            // Show/hide center translation pane based on mode
            // Sentence mode: only left (anagram list) + right (Tarot). Center hidden.
            // Word mode: left + center (direct glossary translation). Right hidden.
            StoryColumn.Width = isSentence ? new System.Windows.GridLength(0) : new System.Windows.GridLength(2.2, System.Windows.GridUnitType.Star);
            StoryGapColumn.Width = isSentence ? new System.Windows.GridLength(0) : new System.Windows.GridLength(14);

            StatusTextBlock.Text = isSentence ? "Reading the stars for your question..." : "Unraveling single-word anagrams...";

            try
            {
                var anagrams = new ObservableCollection<string>();
                var translationItems = new ObservableCollection<TranslationItem>();
                SynthesisData? synthesisData = null;
                WordAnalysis? rootAnalysis = null;
                TarotResult? tarotResult = null;
                
                List<string> rawAnagrams = new List<string>();
                List<string> rawResults = new List<string>();

                await Task.Run(() =>
                {
                    if (!isSentence)
                    {
                        rawResults = anagramGenerator.GenerateAnagrams(input, maxResults: 50);
                        rawAnagrams = rawResults;
                    }

                    if (!isSentence && rawAnagrams.Count > 0)
                    {
                        rootAnalysis = NumerologyEngine.AnalyzeWord(input);
                        if (weaver != null)
                            synthesisData = weaver.GenerateShamanisticSynthesis(input, rawAnagrams);
                    }
                    else if (isSentence)
                    {
                        string[] allWords = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        tarotResult = TarotEngine.CollapseVibration(allWords);
                        rootAnalysis = NumerologyEngine.AnalyzeWord(input.Replace(" ", ""));
                    }
                });

                LoadingText.Visibility = Visibility.Collapsed;

                if (!isSentence && rawAnagrams.Count == 0)
                {
                    StatusTextBlock.Text = "The void returned silence. No perfect English resonances found.";
                    return;
                }
                
                // Populate anagram list directly on the UI thread
                if (!isSentence)
                {
                    for (int i = 0; i < rawAnagrams.Count; i++)
                    {
                        anagrams.Add($"✦ {i + 1,2}. {rawAnagrams[i].ToUpper()}");
                    }
                }
                
                AnagramListBox.ItemsSource = anagrams;
                AnagramCountText.Text = $"{anagrams.Count} results";

                // Generate translations sequentially (keep UI responsive)
                TranslationListBox.ItemsSource = translationItems;
                
                if (!isSentence)
                {
                    for (int i = 0; i < rawAnagrams.Count; i++)
                    {
                        var translated = await WordTranslator.TranslateLineAsync(i + 1, rawAnagrams[i]);
                        _ = Dispatcher.BeginInvoke(new Action(() => translationItems.Add(translated)));
                    }

                    // Show Synthesis in Pane 3 for single words
                    SynthesisBorder.Visibility = Visibility.Visible;
                    if (synthesisData != null)
                    {
                        SynthesisHeaderText.Text = synthesisData.HeaderText;
                        OneLineStoryText.Text = synthesisData.OneLineStory;
                        NumerologySummaryText.Text = synthesisData.NumerologySummary;
                        FullStoryText.Text = synthesisData.FullStory;
                        SynthesisFooterText.Text = synthesisData.FooterText;
                        
                        // Automatically scroll to top
                        SynthesisScrollViewer.ScrollToTop();
                    }
                    TarotBorder.Visibility = Visibility.Collapsed;
                }
                else
                {
                    SynthesisBorder.Visibility = Visibility.Collapsed;
                    if (tarotResult != null)
                        ShowTarotCard(tarotResult);
                }

                // Show Numerology Header for the main word
                if (rootAnalysis != null)
                {
                    NumerologyHeaderPanel.Visibility = Visibility.Visible;
                    RootInfoText.Text = $"ROOT: {rootAnalysis.PythagoreanRoot} ({rootAnalysis.NarrativeTone.ToUpper()}) • {rootAnalysis.ElementalTone.ToUpper()}";
                    ElementalAffirmationText.Text = NumerologyEngine.GetWiccanAffirmation(rootAnalysis.PythagoreanRoot);
                }

                StatusTextBlock.Text = isSentence
                    ? $"Prophecy sealed. Card: {tarotResult?.CardName ?? "Unknown"}"
                    : "Word unraveled. Definitions drawn from the ether.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Weave error:\n" + ex.ToString(), "Error");
                StatusTextBlock.Text = "Error in the weave.";
            }
            finally
            {
                isProcessing = false;
                MystifyButton.IsEnabled = true;
                LoadingText.Visibility = Visibility.Collapsed;
                if (TaskbarItemInfo != null)
                    TaskbarItemInfo.ProgressState = System.Windows.Shell.TaskbarItemProgressState.None;
            }
        }

        private void ShowTarotCard(TarotResult result)
        {
            TarotNameText.Text = result.CardName.ToUpper();
            TarotVerdictText.Text = result.Verdict.ToUpper();
            TarotExplanationText.Text = result.Explanation;

            // Load the card image from embedded WPF Resource
            // Files are stored as "Resources/Tarot/XX_CardName.jpg" in the project
            string imageKey = result.Number switch
            {
                0  => "00_Fool",
                1  => "01_Magician",
                2  => "02_HighPriestess",
                3  => "03_Empress",
                4  => "04_Emperor",
                5  => "05_Hierophant",
                6  => "06_Lovers",
                7  => "07_Chariot",
                8  => "08_Strength",
                9  => "09_Hermit",
                10 => "10_WheelOfFortune",
                11 => "11_Justice",
                12 => "12_HangedMan",
                13 => "13_Death",
                14 => "14_Temperance",
                15 => "15_Devil",
                16 => "16_Tower",
                17 => "17_Star",
                18 => "18_Moon",
                19 => "19_Sun",
                20 => "20_Judgment",
                21 => "21_World",
                _  => "00_Fool"
            };

            try
            {
                // WPF Resource URI: pack://application:,,,/Resources/Tarot/XX_Card.jpg
                var uri = new Uri($"pack://application:,,,/Resources/Tarot/{imageKey}.jpg");
                TarotImage.Source = new BitmapImage(uri);
            }
            catch
            {
                TarotImage.Source = null; // Graceful fallback if image is missing
            }

            // Fade-in animation for the tarot panel
            TarotBorder.Visibility = Visibility.Visible;
            TarotBorder.Opacity = 0;
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(700));
            TarotBorder.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }
        // ── LINK PANE 1 AND PANE 2 ────────────────────────────────────────────────
        private void AnagramListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isProcessing) return;
            // Snap Panel 2 to the same index as Panel 1
            if (AnagramListBox.SelectedIndex >= 0 && AnagramListBox.SelectedIndex < TranslationListBox.Items.Count)
            {
                TranslationListBox.SelectedIndex = AnagramListBox.SelectedIndex;
                TranslationListBox.ScrollIntoView(TranslationListBox.SelectedItem);
            }
        }

        private void TranslationListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isProcessing) return;
            
            // If the user selects a translation block, highlight the source anagram in Pane 1
            if (TranslationListBox.SelectedIndex >= 0 && TranslationListBox.SelectedIndex < AnagramListBox.Items.Count)
            {
                AnagramListBox.SelectedIndex = TranslationListBox.SelectedIndex;
                AnagramListBox.ScrollIntoView(AnagramListBox.SelectedItem);
            }
        }

        // ── PANE 3 ANCHOR NAVIGATION ─────────────────────────────────────────────
        private void ScrollToElement(FrameworkElement target)
        {
            if (SynthesisScrollViewer.Content is UIElement content)
            {
                try
                {
                    var transform = target.TransformToVisual(content);
                    var position = transform.Transform(new Point(0, 0));
                    SynthesisScrollViewer.ScrollToVerticalOffset(position.Y);
                }
                catch { } // Suppress error if UI is not fully rendered
            }
        }

        private void ScrollToSynopsis_Click(object sender, RoutedEventArgs e)
        {
            ScrollToElement(SynopsisAnchor);
        }

        private void ScrollToLexicon_Click(object sender, RoutedEventArgs e)
        {
            ScrollToElement(LexiconAnchor);
        }

        private void ScrollToFullStory_Click(object sender, RoutedEventArgs e)
        {
            ScrollToElement(FullStoryAnchor);
        }

        private void SynthesisScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            // Show the BackToTopButton if scrolled down more than 100 pixels
            if (SynthesisScrollViewer.VerticalOffset > 100)
            {
                BackToTopButton.Visibility = Visibility.Visible;
            }
            else
            {
                BackToTopButton.Visibility = Visibility.Collapsed;
            }
        }

        private void BackToTopButton_Click(object sender, RoutedEventArgs e)
        {
            SynthesisScrollViewer.ScrollToTop();
        }

        // ── MYTHOS MODAL LAUNCHERS ───────────────────────────────────────────────
        private void OpenMythosModal_Click(object sender, RoutedEventArgs e)
        {
            MythosModal.Visibility = Visibility.Visible;
            MythosModal.Opacity = 0;
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(400));
            MythosModal.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }

        private void CloseMythosModal_Click(object sender, RoutedEventArgs e)
        {
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
            fadeOut.Completed += (s, args) => MythosModal.Visibility = Visibility.Collapsed;
            MythosModal.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }

        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            // Open default browser to the URI
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = e.Uri.AbsoluteUri,
                UseShellExecute = true
            });
            e.Handled = true;
        }

        private async Task CheckVersionAsync()
        {
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(5);
                
                // Fetch the online version string
                string onlineVersion = (await client.GetStringAsync(VERSION_URL)).Trim();
                
                // Update UI: Online
                Dispatcher.Invoke(() => {
                    CheckingCircle.Visibility = Visibility.Collapsed;
                    OnlineCircle.Visibility = Visibility.Visible;
                    OfflineX.Visibility = Visibility.Collapsed;
                    VersionStatusGrid.ToolTip = $"Connection Active (v{CURRENT_VERSION})";
                });

                // Version Comparison
                if (System.Version.TryParse(onlineVersion, out var online) && 
                    System.Version.TryParse(CURRENT_VERSION, out var local))
                {
                    if (online > local)
                    {
                        Dispatcher.Invoke(() => {
                            UpdateModal.Visibility = Visibility.Visible;
                            UpdateModal.Opacity = 0;
                            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(600));
                            UpdateModal.BeginAnimation(UIElement.OpacityProperty, fadeIn);
                        });
                    }
                }
            }
            catch
            {
                // Update UI: Offline
                Dispatcher.Invoke(() => {
                    CheckingCircle.Visibility = Visibility.Collapsed;
                    OnlineCircle.Visibility = Visibility.Collapsed;
                    OfflineX.Visibility = Visibility.Visible;
                    VersionStatusGrid.ToolTip = "Connection Severed (Offline Mode)";
                });
            }
        }

        private void DownloadUpdate_Click(object sender, RoutedEventArgs e)
        {
            Process.Start(new ProcessStartInfo { FileName = UPDATE_URL, UseShellExecute = true });
            CloseUpdateModal_Click(sender, e);
        }

        private void CloseUpdateModal_Click(object sender, RoutedEventArgs e)
        {
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(400));
            fadeOut.Completed += (s, args) => UpdateModal.Visibility = Visibility.Collapsed;
            UpdateModal.BeginAnimation(UIElement.OpacityProperty, fadeOut);
        }
    }
}