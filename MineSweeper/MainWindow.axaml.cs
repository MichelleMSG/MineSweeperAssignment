using System;
using System.Diagnostics;
using System.Drawing;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace MineSweeper;

public partial class MainWindow : Window
{
    private GameBoard board; // makes the game board accessible to other methods

    private int safeBtnsClicked; // tracks the amout of buttons without mines clicked 

    public Stopwatch timer = new Stopwatch(); //creates our stopwatch object


    public MainWindow()
    {
        InitializeComponent();
        CreateBoard();
    }

    private void CreateBoard()
    {
        /***
         * makes sure the rows and columns are cleared from previous games
         */
        gameGrid.RowDefinitions.Clear();
        gameGrid.ColumnDefinitions.Clear();
        /***
         * here we create the board itself
         */
        board = new GameBoard();

        /***
         * creates our game boards rows and columns
         */
        for (int boardSize = 0;
             boardSize < 9;
             boardSize++) //loops 9 times to create the 9 rows and columns starting at index 0
        {
            gameGrid.RowDefinitions
                .Add(new RowDefinition()); //references grid name "gameGrid" to add a row each time the loop runs
            gameGrid.ColumnDefinitions.Add(
                new ColumnDefinition()); //references grid name "gameGrid" to add a column each time the loop runs
        }

        /***
         * Here we create the buttons for the board and add it to our grid
         */
        for (int i = 0; i < 9; i++)
        {
            for (int j = 0; j < 9; j++)
            {
                Button btn = new Button();
                btn.FontSize = 35;
                btn.HorizontalContentAlignment = HorizontalAlignment.Center;

                gameGrid.Children.Add(btn);
                Grid.SetRow(btn, i);
                Grid.SetColumn(btn, j);
                btn.HorizontalAlignment = HorizontalAlignment.Stretch;
                btn.VerticalAlignment = VerticalAlignment.Stretch;
                btn.Tag = board.fieldElement[i, j];
                btn.Click += Button_Click;
            }
        }
    }

    /***
     * Creates the functions for the game elements
     */

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        Button btn = (Button)sender;

        /***
         * ensures we cant click the same button twice
         */
        if (!btn.IsEnabled)
        {
            return;
        }

        timer.Start(); //starts the timer once the first button is clicked

        btn.IsEnabled = false;


        MineFieldElement
            fieldSquare = (MineFieldElement)btn.Tag; // retrieves the MineFieldElement stored in the button's Tag
        


        if (fieldSquare.mineField)
        {
            timer.Stop();
            loseScreen.IsVisible = true;
            losingMessage.Text = $"..... great work, you got us all blown up!..." +
                                 $" and in only {timer.Elapsed.Minutes} minutes " +
                                 $" and {timer.Elapsed.Seconds} seconds";
        }
        else
        {
            /***
             * gets us the position from the button who's tag we have retrieved
             */
            int row = Grid.GetRow(btn);
            int col = Grid.GetColumn(btn);

            /***
             * checks the neighboring tiles for mines
             */
            int minesNearby = 0;

            for (int i = -1; i <= +1; i++)
            {
                for (int j = -1; j <= +1; j++)
                {
                    int neighboringRow = row + i;
                    int neighboringCol = col + j;

                    /***
                     * makes sure the neighboring position is within the board's boundaries
                     */
                    if (neighboringRow >= 0 && neighboringRow <= 8 &&
                        neighboringCol >= 0 && neighboringCol <= 8)
                    {
                        MineFieldElement neighborFieldElement =
                            board.fieldElement[neighboringRow, neighboringCol];

                        /***
                         * if the neighboring field contains a mine, increase the mine counter
                         */
                        if (neighborFieldElement.mineField)
                        {
                            minesNearby++;
                        }
                    }
                }
            }

            btn.Content = minesNearby.ToString(); //shows the number of mines nearby on the button


            
            

            safeBtnsClicked++; // adds to our counter of safe buttons clicked


            int totalAmountOfBtns = board.fieldElement.GetLength(0) *
                                    board.fieldElement.GetLength(1);

            int amountOfSafeBtns = totalAmountOfBtns - board.mineAmount;
            if (amountOfSafeBtns == safeBtnsClicked)
            {
                timer.Stop();
                winScreen.IsVisible = true;
                winningMessage.Text = $"disarming bombs better than Soap McTavish?" +
                                      $" you could never, but you did decent!\n" +
                                      $" Took ya {timer.Elapsed.Minutes} minutes " +
                                      $" and {timer.Elapsed.Seconds} seconds";
            }
        }
    }

    private void ResetBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        timer.Reset(); //resets our timer so its ready for a new game
        safeBtnsClicked = 0; // resets the buttons we clicked to win
        gameGrid.Children.Clear(); //removes the old buttons
        CreateBoard(); //creates a new board and its buttons for us to play on
        winScreen.IsVisible = false; //removes our winning screen from being visible to the player
    }

    private void looserResetBtn_OnClick(object? sender, RoutedEventArgs e)
    {
        timer.Reset(); //resets our timer so its ready for a new game
        safeBtnsClicked = 0; // resets the buttons we clicked to win
        gameGrid.Children.Clear(); //removes the old buttons
        CreateBoard(); //creates a new board and its buttons for us to play on
        loseScreen.IsVisible = false; //removes our loser screen from being visible to the player
    }
}