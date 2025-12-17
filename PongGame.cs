using System;
using System.Drawing;
using System.Windows.Forms;

public class PongGame : Form
{
    private const int PaddleWidth = 10;
    private const int PaddleHeight = 100;
    private const int BallSize = 10;

    private int playerScore = 0;
    private int computerScore = 0;

    private Timer gameTimer;
    private Rectangle playerPaddle;
    private Rectangle computerPaddle;
    private Rectangle ball;

    private int ballSpeedX = 4;
    private int ballSpeedY = 4;

    public PongGame()
    {
        this.Text = "Pong Game";
        this.Size = new Size(800, 600);
        this.BackColor = Color.Black;

        playerPaddle = new Rectangle(30, (this.ClientSize.Height - PaddleHeight) / 2, PaddleWidth, PaddleHeight);
        computerPaddle = new Rectangle(this.ClientSize.Width - 30 - PaddleWidth, (this.ClientSize.Height - PaddleHeight) / 2, PaddleWidth, PaddleHeight);
        ball = new Rectangle((this.ClientSize.Width - BallSize) / 2, (this.ClientSize.Height - BallSize) / 2, BallSize, BallSize);

        gameTimer = new Timer();
        gameTimer.Interval = 16; // ~60 FPS
        gameTimer.Tick += UpdateGame;
        gameTimer.Start();

        this.KeyDown += HandleKeyDown;
        this.KeyUp += HandleKeyUp;
        this.MouseMove += HandleMouseMove;

        Application.ApplicationExit += (sender, e) => gameTimer.Stop();
    }

    private void UpdateGame(object sender, EventArgs e)
    {
        ball.X += ballSpeedX;
        ball.Y += ballSpeedY;

        // Ball collision with top and bottom
        if (ball.Y <= 0 || ball.Y >= this.ClientSize.Height - BallSize)
        {
            ballSpeedY = -ballSpeedY;
        }

        // Ball collision with paddles
        if (ball.IntersectsWith(playerPaddle) || ball.IntersectsWith(computerPaddle))
        {
            ballSpeedX = -ballSpeedX;
        }

        // Ball goes out of bounds
        if (ball.X <= 0)
        {
            computerScore++;
            ResetBall();
        }
        else if (ball.X >= this.ClientSize.Width - BallSize)
        {
            playerScore++;
            ResetBall();
        }

        // Computer paddle movement
        if (ball.Y + BallSize / 2 < computerPaddle.Y + PaddleHeight / 2)
        {
            computerPaddle.Y -= 4;
        }
        else if (ball.Y + BallSize / 2 > computerPaddle.Y + PaddleHeight / 2)
        {
            computerPaddle.Y += 4;
        }

        this.Invalidate();
    }

    private void ResetBall()
    {
        ball.X = (this.ClientSize.Width - BallSize) / 2;
        ball.Y = (this.ClientSize.Height - BallSize) / 2;
        ballSpeedX = -ballSpeedX;
    }

    private void HandleKeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Up)
        {
            playerPaddle.Y -= 20;
        }
        else if (e.KeyCode == Keys.Down)
        {
            playerPaddle.Y += 20;
        }
    }

    private void HandleKeyUp(object sender, KeyEventArgs e)
    {
        // Additional handling if needed
    }

    private void HandleMouseMove(object sender, MouseEventArgs e)
    {
        playerPaddle.Y = e.Y - PaddleHeight / 2;
        playerPaddle.Y = Math.Max(0, Math.Min(playerPaddle.Y, this.ClientSize.Height - PaddleHeight));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.FillRectangle(Brushes.White, playerPaddle);
        g.FillRectangle(Brushes.White, computerPaddle);
        g.FillRectangle(Brushes.White, ball);

        // Draw scores
        string scoreText = $"Player: {playerScore}  Computer: {computerScore}";
        Font font = new Font("Arial", 16);
        SizeF scoreSize = g.MeasureString(scoreText, font);
        g.DrawString(scoreText, font, Brushes.White, (this.ClientSize.Width - scoreSize.Width) / 2, 10);

        base.OnPaint(e);
    }

    public static void Main()
    {
        Application.Run(new PongGame());
    }
}