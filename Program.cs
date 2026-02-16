using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TicTacToe
{
    class Program
    {

        // variable declarations
        public static bool quitgame = false;
        public static bool playerturn = true;
        public static char[,] board; // plateau de jeu 3x3

        // Fonction de jeux

        public static void Playerturn()
        {
            // ou se trouve le joueur sur la grille?
            //le curseur sera sur un ligne et un colonne
            var (row, col) = (0, 0);
            // le curseur a-t-il ete bouger?
            bool moved = false;

            //Boucle pour deplacer le curseur à l'ecran
            while (!quitgame && !moved)
            {
                Console.Clear();
                // Afficher la grille
                RenderBoard();
                Console.WriteLine();
                // Afficher les instruction a suivre
                Console.WriteLine("Choisissez une case valide puis Appuyer sur [Enter].");
                // Afficher le curseur
                Console.SetCursorPosition(col * 6 + 1, row * 4 + 1);
                // Attendre l'utilisateur réalise une action(Key)
                switch (Console.ReadKey(true).Key)
                {

                    //Quitter le jeux
                    case ConsoleKey.Escape:
                        quitgame = true;
                        Console.Clear();
                        break;
                    // Gerer les fleches du clavier
                    //pour déplacer le curseur à l'ecran
                    case ConsoleKey.RightArrow:
                        if (col >= 2) //si on est a la derniere colonne
                            col = 0; // revenir a la premiere colonne
                        else
                            col++;  // avancer d'une colonne
                        break;

                    case ConsoleKey.LeftArrow:
                        if (col <= 0) //si on est a la premiere colonne
                            col = 2; // revenir a la derniere colonne
                        else
                            col--;  // reculer d'une colonne
                        break;

                    case ConsoleKey.DownArrow:
                        if (row >= 2) //si on est a la derniere ligne
                            row = 0; // revenir a la premiere ligne
                        else
                            row++;  // avancer d'une ligne
                        break;

                    case ConsoleKey.UpArrow:
                        if (row <= 0) //si on est a la premiere ligne
                            row = 2; // revenir a la derniere ligne
                        else
                            row--;  // reculer d'une ligne
                        break;

                    // Selectionner une case et valider le choix
                    case ConsoleKey.Enter:
                        if (board[row, col] == ' ') // si la case est vide
                        {
                            board[row, col] = 'X'; // placer le symbole du joueur
                            moved = true; // le joueur a bougé
                        }
                        break;
                }


            }

        }

        public static void ComputerTurn()
        {

            var empty = new List<(int, int)>(); // liste des cases vides

            // Double boucle pour parcourir le plateau
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    // Si la case est vide, l'ajouter à la liste
                    if (board[i, j] == ' ')
                    {
                        empty.Add((i, j));
                    }

                }

            }

            // Ou est-ce que l'ordinateur peut jouer?
            if (empty.Count > 0)
            {
                var rand = new Random();
                var (row, col) = empty[rand.Next(0, empty.Count)];
                board[row, col] = 'O'; // placer le symbole de l'ordinateur
            }
        }

        // Vérifier les lignes, colonnes et diagonales pour une victoire
        public static bool checkLines(char symbol)
        {

            // vérifier les lignes et colonnes
            for (int i = 0; i < 3; i++)
            {
                if ((board[i, 0] == symbol && board[i, 1] == symbol && board[i, 2] == symbol) || (board[0, i] == symbol && board[1, i] == symbol && board[2, i] == symbol))

                    return true;

            }
            // vérifier les diagonales
            if ((board[0, 0] == symbol && board[1, 1] == symbol && board[2, 2] == symbol) || (board[0, 2] == symbol && board[1, 1] == symbol && board[2, 0] == symbol))

                return true;


            return false;




        }

        public static void EndGame(string message)
        {
            Console.Clear();
            RenderBoard();
            Console.WriteLine();
            Console.WriteLine(message);
        }

        // Vérifier si le plateau est plein (match nul)
        public static bool checkDraw() =>
            board.Cast<char>().All(c => c != ' ');


        // Afficher le plateau
        public static void RenderBoard()
        {
            Console.WriteLine();
            Console.WriteLine($"{board[0, 0]}   |  {board[0, 1]}  |  {board[0, 2]}");
            Console.WriteLine("    |     |");
            Console.WriteLine("----+-----+----");
            Console.WriteLine("    |     |");
            Console.WriteLine($"{board[1, 0]}   |  {board[1, 1]}  |  {board[1, 2]}");
            Console.WriteLine("    |     |");
            Console.WriteLine("----+-----+----");
            Console.WriteLine("    |     |");
            Console.WriteLine($"{board[2, 0]}   |  {board[2, 1]}  |  {board[2, 2]}");
        }

        public static void Play()
        {

            //boucle de jeu / game loop

            while (!quitgame) // tant que le jeu tourne
            {
                // plateau du jeu 3x3
                board = new char[3, 3]
                    {
                        { ' ', ' ', ' '  },
                        { ' ', ' ', ' ' },
                        { ' ', ' ', ' ' }
                    };
                while (!quitgame)
                {
                    // Tour de joueur
                    if (playerturn)
                    {
                        Playerturn();
                        if (checkLines('X'))
                        {
                            EndGame("Vous avez gagné!");
                            break;
                        }
                    }
                    // tour de l'ordinateur
                    else
                    {
                        ComputerTurn();
                        if (checkLines('O'))
                        {
                            EndGame("L'ordinateur a gagné!");
                            break;
                        }
                    }
                    // changer joueur
                    playerturn = !playerturn;
                    // verifier si match nul
                    if (checkDraw())
                    {
                        EndGame("Match Nul!");
                        break;
                    }

                }

                if (!quitgame)
                {
                    //instruction
                    Console.WriteLine("Appuyer sur [Esc] pour sortir du jeu, [Enter] pour rejouer.");
                    // récuperation de touche du clavier
                GetKey:
                    switch (Console.ReadKey(true).Key)
                    {
                        //Rejouer
                        case ConsoleKey.Enter:
                            Console.Clear();
                            break;

                        //Quitter le jeux
                        case ConsoleKey.Escape:
                            quitgame = true;
                            Console.Clear();
                            break;

                        // tester une autre touche
                        default:
                            goto GetKey;
                    }

                }

            }



        }

        // fonction main
        static void Main(string[] args)
        {

            Play();

        }
    }
}