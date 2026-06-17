using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SnakeGame
{
    public partial class Form1 : Form
    {
        int maxXpos;
        int maxYpos;
        private List<Circle> Snake = new List<Circle>(); // list for the snake
        private Circle food = new Circle();

        public Form1()
        {
            InitializeComponent();

            new Settings();
            GameTimer.Interval = 1000/Settings.Speed;
            //GameTimer.Tick += UpdateScreen;
            GameTimer.Start();

            startGame();
        }
        private void UpdateScreen(object sender, EventArgs e)//Boy sure do hope I put this in the correct spot
        {
            SelfMove();
            
            if (Settings.GameOver == true)
            {
                if (Input.KeyPress(Keys.Enter))
                { 
                        startGame();
                }
                }
           /* else
            {
                if (Input.KeyPress(Keys.Right) && Settings.direction != Directions.Left)
                {
                    Settings.direction = Directions.Right;
                }
                else if (Input.KeyPress(Keys.Left) && Settings.direction != Directions.Right)
                {
                    Settings.direction = Directions.Left;
                }
                else if (Input.KeyPress(Keys.Up) && Settings.direction != Directions.Down)
                {
                    Settings.direction = Directions.Up;
                }
                else if (Input.KeyPress(Keys.Down) && Settings.direction != Directions.Up)
                {
                    Settings.direction = Directions.Down;
                }
                //movePlayer();
            }*/
            pbCanvas.Invalidate(); // refreshes the things visuals

        }

        // Not in tutorial, but it gets angry if I remove it
        /*private void GameTimer_Tick(object sender, EventArgs e)
        {
           
        } */
        private void KeyIsDown(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, true);
        }

        private void KeyIsUp(object sender, KeyEventArgs e)
        {
            Input.ChangeState(e.KeyCode, false);
        }

        private void UpdateGraphics(object sender, PaintEventArgs e)
        {
            Graphics canvas = e.Graphics;

            if(Settings.GameOver == false)
            {
                Brush snakeColour; //learn what this is
               
                for(int i = 0; i < Snake.Count; i++)
                {
                    if(i == 0)
                    {
                        snakeColour = Brushes.Black;
                    } else
                    {
                        snakeColour = Brushes.Green;
                    }
                    canvas.FillEllipse(snakeColour, new Rectangle(Snake[i].x * Settings.Width, Snake[i].y * Settings.Height, Settings.Width, Settings.Height));
                    canvas.FillEllipse(snakeColour, new Rectangle(food.x * Settings.Width, food.y * Settings.Height, Settings.Width, Settings.Height));
                }
            }
            else
            {
                string gameOver = "You died \n" + "Score was " + Settings.Score + "\n press enter to restart :)";
                label3.Text = gameOver;
                label3.Visible = true;
            }
        }


        private void startGame()
        {
            label3.Visible = false;
            new Settings();
            Snake.Clear();
            Circle head = new Circle {x = 10, y =5};
            Snake.Add(head);
            label2.Text = Settings.Score.ToString();
            generateFood();
        }
        private bool moveRight;
        private bool moveLeft;
        private bool moveUp;
        private bool moveDown;
        private void movePlayer()
        {
            int maxXpos = pbCanvas.Size.Width / Settings.Width;
            int maxYpos = pbCanvas.Size.Height / Settings.Height;
            for (int i = Snake.Count-1; i >= 0; i--)//changed this
            {
                if(i == 0) //if head???
                {
                    Console.WriteLine(Settings.direction);
                    switch (Settings.direction)
                    {
                        case Directions.Right:
                            for (int j = 1; j < Snake.Count; j++)
                            {
                                if ((Snake[0].x + 1 == Snake[j].x && Snake[i].y == Snake[j].y) || Snake[0].x +1 <  0 || Snake[0].x + 1 >= maxXpos) 
                                {
                                    canMove = false;
                                }
                            }
                            if (canMove == true)Snake[i].x++;
                            break;
                        case Directions.Left:
                            for (int j = 0; j < Snake.Count; j++)
                            {
                                if (Snake[0].x - 1 == Snake[j].x && Snake[i].y == Snake[j].y || Snake[0].x - 1 < 0 || Snake[0].x - 1 >= maxXpos) 
                                {
                                    canMove = false;
                                }
                            }
                            if (canMove == true) Snake[i].x--;
                            break;
                        case Directions.Up:
                            for (int j = 0; j < Snake.Count; j++)
                            {
                                if (Snake[0].y - 1 == Snake[j].y && Snake[i].x == Snake[j].x || Snake[0].y - 1 < 0 || Snake[0].y - 1 >= maxYpos)
                                {
                                    canMove = false;
                                }
                            }
                            if (canMove == true) Snake[i].y--;
                            break;
                        case Directions.Down:
                            for (int j = 0; j < Snake.Count; j++)
                            {
                                if (Snake[0].y + 1 == Snake[j].y && Snake[i].x == Snake[j].x || Snake[0].y + 1 < 0 || Snake[0].y + 1 >= maxYpos)
                                {
                                    canMove = false;
                                }
                            }
                            if (canMove == true) Snake[i].y++;
                            break; 
                    }
                    if (canMove == false)
                    {
                        canMove = true;
                        moveRight = true;
                        moveLeft = true;
                        moveUp = true;
                        moveDown = true;
                        for (int j = 0; j < Snake.Count; j++)
                        {
                            if (Snake[0].x + 1 == Snake[j].x && Snake[0].y == Snake[j].y || Snake[0].x + 1 < 0 || Snake[0].x + 1 >= maxXpos) moveRight = false;
                            if (Snake[0].x - 1 == Snake[j].x && Snake[0].y == Snake[j].y || Snake[0].x - 1 < 0 || Snake[0].x - 1 >= maxXpos) moveLeft = false;
                            if (Snake[0].y + 1 == Snake[j].y && Snake[0].x == Snake[j].x || Snake[0].y + 1 < 0 || Snake[0].y + 1 >= maxYpos) moveDown = false;
                            if (Snake[0].y - 1 == Snake[j].y && Snake[0].x == Snake[j].x || Snake[0].y - 1 < 0 || Snake[0].y - 1 >= maxYpos) moveUp = false;

                        }
                        if (moveRight == true) Snake[0].x++;
                        else if (moveLeft == true) Snake[0].x--;
                        else if (moveUp == true) Snake[0].y--;
                        else if (moveDown == true) Snake[0].y++;
                    }




                    //Wall collision
                    if (Snake[i].x < 0 || Snake[i].y < 0 || Snake[i].x >= maxXpos || Snake[i].y >= maxYpos)
                    {
                        die();
                    }

                    //Snake body collision
                    for (int j = 1; j < Snake.Count; j++)
                    {
                        if (Snake[i].x == Snake[j].x && Snake[i].y == Snake[j].y)
                        {
                           die();
                        }
                    }
                    if(Snake[i].x == food.x && Snake[i].y == food.y)
                    {
                        eat();
                    }
                }
                else
                {
                    Snake[i].x = Snake[i - 1].x;
                    Snake[i].y = Snake[i - 1].y;
                }
            }
            

        }
        private void generateFood()
        {
            maxXpos = pbCanvas.Size.Width / Settings.Width;
            maxYpos = pbCanvas.Size.Height / Settings.Height;
            Random rnd = new Random();
            
            food = new Circle { x = rnd.Next(0, maxXpos), y = rnd.Next(0, maxYpos)};
        }
        private void eat()
        {
            Circle body = new Circle
            {
                x = Snake[Snake.Count - 1].x,
                y = Snake[Snake.Count - 1].y
            };
            Snake.Add(body);
            Settings.Score += Settings.Points;
            label2.Text = Settings.Score.ToString();
            generateFood();
        }
        private void die()
        {
            Settings.GameOver = true;
        }
        private int moveTimer = 0;
        private void SelfMove()
        {
            if (moveTimer == 0)
            {
                if (food.x < Snake[0].x && Settings.direction != Directions.Right)
                {
                    ChangeDirection("Left");
                }

                else if (food.x > Snake[0].x && Settings.direction != Directions.Left)
                {
                    ChangeDirection("Right");
                }
                else if (food.y > Snake[0].y && Settings.direction != Directions.Up)
                {
                    ChangeDirection("Down");
                }
                else if (food.y < Snake[0].y && Settings.direction != Directions.Down)
                {
                    ChangeDirection("Up");
                }
                else if (food.x < Snake[0].x && Settings.direction == Directions.Right && Snake[0].y == food.y)
                {
                    ChangeDirection("Down");
                }
                else if (food.x > Snake[0].x && Settings.direction == Directions.Left && Snake[0].y == food.y)
                {
                    ChangeDirection("Down");
                }
                else if (food.y > Snake[0].y && Settings.direction == Directions.Up && Snake[0].x == food.x)
                {
                    ChangeDirection("Left");
                }
                else if (food.y < Snake[0].y && Settings.direction == Directions.Down)
                {
                    ChangeDirection("Left");
                }
            }
            else moveTimer -= 1;
            movePlayer();

        }
        private bool canMove = true;
        private void ChangeDirection(string directionInput)
        {
            canMove = true;
            if (Snake.Count > 3)
            {
                switch (directionInput)
                {
                    case "Right":
                        for (int i = 3; i < Snake.Count; i++)
                        {
                            if (Snake[0].x + 1 == Snake[i].x && Snake[0].y == Snake[i].y) canMove = false;
                            
                        }
                        break;
                    case "Left":
                        for (int i = 3; i < Snake.Count; i++)
                        {
                            if (Snake[0].x - 1 == Snake[i].x && Snake[0].y == Snake[i].y) canMove = false;
                        }
                        break;
                    case "Up":
                        for (int i = 3; i < Snake.Count; i++)
                        {
                            if (Snake[0].x == Snake[i].x && Snake[0].y - 1 == Snake[i].y) canMove = false;
                        }
                        break;
                    case "Down":
                        for (int i = 3; i < Snake.Count; i++)
                        {
                            if (Snake[0].x == Snake[i].x && Snake[0].y + 1 == Snake[i].y) canMove = false;
                        }
                        break;

                }
            }
            if (canMove == true)Settings.direction = (Directions)Enum.Parse(typeof(Directions), directionInput);
        }
    }
}
