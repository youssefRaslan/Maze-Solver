namespace Maze_Solver
{
    public partial class Form1 : Form
    {
       
        private TableLayoutPanel gridPanel;
        private Panel? startPanel = null;
        private Panel? goalPanel = null;
        private int gridSize = 15;
       
        private Label lblTime;
        private Label lblVisited;
        private Label lblPath;
        private NumericUpDown numDelay;
        private Label lblCompareResults;
        
        private int[,] mazeGrid;
      
        private Node? startNode;
       
        private Node? goalNode;
      
        private bool[,] visited;
      
        public Form1()
        {
            InitializeComponent();
            SetupUI(); 
        }
       
        private void SetupUI()
        { 

            this.Text = "Maze Solver";
            this.ClientSize = new Size(850, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
           
            Panel sidebar = new Panel { Dock = DockStyle.Right, Width = 200, Padding = new Padding(10) };
           
            FlowLayoutPanel fps = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
          
            Button btnGenerate = new Button { Text = "Generate Maze", Width = 180, Height = 40, Margin = new Padding(0, 0, 0, 10) };
            Button btnClear = new Button { Text = "Clear Grid", Width = 180, Height = 40, Margin = new Padding(0, 0, 0, 10) };
            Button btnBFS = new Button { Text = "Run BFS", Width = 180, Height = 40, Margin = new Padding(0, 0, 0, 10) };
            Button btnDFS = new Button { Text = "Run DFS", Width = 180, Height = 40, Margin = new Padding(0, 0, 0, 10) };
            Button btnCompare = new Button { Text = "Compare BFS & DFS", Width = 180, Height = 40, Margin = new Padding(0, 0, 0, 10) };
            
            lblTime = new Label { Text = "Time Taken: 0ms", Width = 180, Margin = new Padding(0, 5, 0, 5) };
            lblVisited = new Label { Text = "Visited Nodes: 0", Width = 180, Margin = new Padding(0, 5, 0, 5) };
            lblPath = new Label { Text = "Path Length: 0", Width = 180, Margin = new Padding(0, 5, 0, 5) };

            Label lblDelay = new Label { Text = "Delay (ms):", Width = 180, Margin = new Padding(0, 5, 0, 0) };
            numDelay = new NumericUpDown { Minimum = 0, Maximum = 1000, Value = 10, Width = 180, Margin = new Padding(0, 0, 0, 10) };

            lblCompareResults = new Label { Text = "Comparison Results:\n-", Width = 180, Height = 150, Margin = new Padding(0, 10, 0, 0) };
            fps.Controls.AddRange(new Control[] { btnGenerate, btnClear, btnBFS, btnDFS, btnCompare, lblTime, lblVisited, lblPath, lblDelay, numDelay, lblCompareResults });
            sidebar.Controls.Add(fps);

            this.Controls.Add(sidebar);
            gridPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = gridSize,
                RowCount = gridSize,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single
            };
            for (int i = 0; i < gridSize; i++)
            {
                gridPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / gridSize));
                gridPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / gridSize));
            }

            InitializeGrid();

            this.Controls.Add(gridPanel);

            btnClear.Click += (s, e) => ClearGrid();
            btnGenerate.Click += (s, e) => GenerateMaze();
            btnBFS.Click += (s, e) => RunBFSAsync();
            btnDFS.Click += (s, e) => RunDFSAsync();
            btnCompare.Click += (s, e) => CompareAlgorithms();
        }
        private void InitializeGrid()
        {
            gridPanel.Controls.Clear();
            startPanel = null;
            goalPanel = null;
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    Panel cell = new Panel
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.White,
                        Margin = new Padding(0)
                    };
                    // إضافة event للماوس
                    cell.MouseDown += Cell_MouseDown;
                    gridPanel.Controls.Add(cell, col, row);
                }
            }
        }
        private void ClearGrid()
        {
            foreach (Control control in gridPanel.Controls)
            {
                if (control is Panel cell)
                {
                    cell.BackColor = Color.White;
                }
            }
            startPanel = null;
            goalPanel = null;
            lblTime.Text = "Time Taken: 0ms";
            lblVisited.Text = "Visited Nodes: 0";
            lblPath.Text = "Path Length: 0";
            lblCompareResults.Text = "Comparison Results:\n-";
        }
        private void GenerateMaze()
        {
            ClearGrid();

            Panel defaultStart = (Panel)gridPanel.GetControlFromPosition(0, 0);
            Panel defaultGoal = (Panel)gridPanel.GetControlFromPosition(gridSize - 1, gridSize - 1);

            defaultStart.BackColor = Color.Green;
            startPanel = defaultStart;

            defaultGoal.BackColor = Color.Red;
            goalPanel = defaultGoal;

            Random rand = new Random();
            bool pathExists = false;
            
            while (!pathExists)
            {
                for (int row = 0; row < gridSize; row++)
                {
                    for (int col = 0; col < gridSize; col++)
                    {
                        Panel cell = (Panel)gridPanel.GetControlFromPosition(col, row);
                        if (cell != startPanel && cell != goalPanel)
                        {
                            if (rand.Next(100) < 30)
                            {
                                cell.BackColor = Color.Black;
                            }
                            else
                            {
                                cell.BackColor = Color.White;
                            }
                        }
                    }
                }

                PrepareGrid();
                var result = RunFastBFS();

                if (result.path.Count > 0)
                {
                    pathExists = true;
                }
            }

            PrepareGrid(); 
        }

        private void CompareAlgorithms()
        {
            PrepareGrid();
            if (startNode == null || goalNode == null)
            {
                MessageBox.Show("Please set both a start (Right-Click -> Green) and a goal (Right-Click twice -> Red).", "Missing Start/Goal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrepareGrid();
            var watchBFS = System.Diagnostics.Stopwatch.StartNew();
            var resultBFS = RunFastBFS();
            watchBFS.Stop();

            PrepareGrid();
            var watchDFS = System.Diagnostics.Stopwatch.StartNew();
            var resultDFS = RunFastDFS();
            watchDFS.Stop();

            string faster = watchBFS.ElapsedMilliseconds < watchDFS.ElapsedMilliseconds ? "BFS" 
                          : watchDFS.ElapsedMilliseconds < watchBFS.ElapsedMilliseconds ? "DFS" : "Tie";

            string shorter = resultBFS.path.Count < resultDFS.path.Count && resultBFS.path.Count > 0 ? "BFS"
                           : resultDFS.path.Count < resultBFS.path.Count && resultDFS.path.Count > 0 ? "DFS" : "Tie";

            if (resultBFS.path.Count == 0 && resultDFS.path.Count == 0)
            {
                shorter = "None (No Path)";
            }

            lblCompareResults.Text = $"Comparison Results:\n" +
                                     $"BFS Time: {watchBFS.ElapsedMilliseconds}ms\n" +
                                     $"DFS Time: {watchDFS.ElapsedMilliseconds}ms\n\n" +
                                     $"BFS Visited: {resultBFS.visitedCount}\n" +
                                     $"DFS Visited: {resultDFS.visitedCount}\n\n" +
                                     $"BFS Path: {resultBFS.path.Count}\n" +
                                     $"DFS Path: {resultDFS.path.Count}\n\n" +
                                     $"Faster: {faster}\n" +
                                     $"Shorter Path: {shorter}";

            PrepareGrid();
        }
        // BFS سريع بدون رسم
        private (List<Node> path, int visitedCount) RunFastBFS()
        {
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(startNode!);
            visited[startNode!.X, startNode.Y] = true;

            int visitedCount = 0;
            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };

            while (queue.Count > 0)
            {
                Node current = queue.Dequeue();
                visitedCount++;

                if (current.X == goalNode!.X && current.Y == goalNode.Y)
                {
                    return (ReconstructPath(current), visitedCount);
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];

                    if (nx >= 0 && nx < gridSize && ny >= 0 && ny < gridSize)
                    {
                        if (mazeGrid[nx, ny] == 0 && !visited[nx, ny])
                        {
                            visited[nx, ny] = true;
                            queue.Enqueue(new Node(nx, ny, current));
                        }
                    }
                }
            }

            return (new List<Node>(), visitedCount);
        }

        // إعادة بناء المسار من الهدف للبداية
        private (List<Node> path, int visitedCount) RunFastDFS()
        {
            Stack<Node> stack = new Stack<Node>();
            stack.Push(startNode!);
            visited[startNode!.X, startNode.Y] = true;

            int visitedCount = 0;
            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };

            while (stack.Count > 0)
            {
                Node current = stack.Pop();
                visitedCount++;

                if (current.X == goalNode!.X && current.Y == goalNode.Y)
                {
                    return (ReconstructPath(current), visitedCount);
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];

                    if (nx >= 0 && nx < gridSize && ny >= 0 && ny < gridSize)
                    {
                        if (mazeGrid[nx, ny] == 0 && !visited[nx, ny])
                        {
                            visited[nx, ny] = true;
                            stack.Push(new Node(nx, ny, current));
                        }
                    }
                }
            }

            return (new List<Node>(), visitedCount);
        }

        private void PrepareGrid()
        {
            mazeGrid = new int[gridSize, gridSize];
            visited = new bool[gridSize, gridSize];
            startNode = null;
            goalNode = null;

            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    Panel cell = (Panel)gridPanel.GetControlFromPosition(col, row);

                    if (cell.BackColor == Color.Blue || cell.BackColor == Color.Yellow)
                    {
                        cell.BackColor = Color.White;
                    }

                    if (cell.BackColor == Color.Black)
                    {
                        mazeGrid[col, row] = 1;
                    }
                    else
                    {
                        mazeGrid[col, row] = 0;
                        if (cell == startPanel)
                        {
                            startNode = new Node(col, row);
                        }
                        else if (cell == goalPanel)
                        {
                            goalNode = new Node(col, row);
                        }
                    }
                }
            }
        }

        private async Task<(List<Node> path, int visitedCount)> DoBFSAsync(int delay)
        {
            if (startNode == null || goalNode == null) return (new List<Node>(), 0);

            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(startNode);
            visited[startNode.X, startNode.Y] = true;

            int visitedCount = 0;

            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };

            while (queue.Count > 0)
            {
                Node current = queue.Dequeue();
                visitedCount++;

                Panel cell = (Panel)gridPanel.GetControlFromPosition(current.X, current.Y);
                if (cell != startPanel && cell != goalPanel)
                {
                    cell.BackColor = Color.Blue;
                }

                if (delay > 0) await Task.Delay(delay);

                if (current.X == goalNode.X && current.Y == goalNode.Y)
                {
                    return (ReconstructPath(current), visitedCount);
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];

                    if (nx >= 0 && nx < gridSize && ny >= 0 && ny < gridSize)
                    {
                        if (mazeGrid[nx, ny] == 0 && !visited[nx, ny])
                        {
                            visited[nx, ny] = true;
                            queue.Enqueue(new Node(nx, ny, current));
                        }
                    }
                }
            }

            return (new List<Node>(), visitedCount);
        }

        private List<Node> ReconstructPath(Node endNode)
        {
            List<Node> path = new List<Node>();
            Node? current = endNode;
            while (current != null)
            {
                path.Add(current);
                current = current.Parent;
            }
            path.Reverse();
            return path;
        }

        private async void RunBFSAsync()
        {
            PrepareGrid();
            if (startNode == null || goalNode == null)
            {
                MessageBox.Show("Please set both a start (Right-Click -> Green) and a goal (Right-Click twice -> Red).", "Missing Start/Goal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int delay = (int)numDelay.Value;
            var watch = System.Diagnostics.Stopwatch.StartNew();

            var result = await DoBFSAsync(delay);

            watch.Stop();

            lblTime.Text = $"Time Taken: {watch.ElapsedMilliseconds}ms";
            lblVisited.Text = $"Visited Nodes: {result.visitedCount}";
            lblPath.Text = $"Path Length: {result.path.Count}";

            await VisualizeResultAsync(result.path, delay);
        }

        private async Task VisualizeResultAsync(List<Node> path, int delay)
        {
            foreach (Node node in path)
            {
                Panel cell = (Panel)gridPanel.GetControlFromPosition(node.X, node.Y);
                if (cell != startPanel && cell != goalPanel)
                {
                    cell.BackColor = Color.Yellow;
                }
                if (delay > 0) await Task.Delay(delay);
            }
        }

        private async void RunDFSAsync()
        {
            PrepareGrid();
            if (startNode == null || goalNode == null)
            {
                MessageBox.Show("Please set both a start (Right-Click -> Green) and a goal (Right-Click twice -> Red).", "Missing Start/Goal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int delay = (int)numDelay.Value;
            var watch = System.Diagnostics.Stopwatch.StartNew();

            var result = await DoDFSAsync(delay);

            watch.Stop();

            lblTime.Text = $"Time Taken: {watch.ElapsedMilliseconds}ms";
            lblVisited.Text = $"Visited Nodes: {result.visitedCount}";
            lblPath.Text = $"Path Length: {result.path.Count}";

            await VisualizeResultAsync(result.path, delay);
        }

        private async Task<(List<Node> path, int visitedCount)> DoDFSAsync(int delay)
        {
            if (startNode == null || goalNode == null) return (new List<Node>(), 0);

            Stack<Node> stack = new Stack<Node>();
            stack.Push(startNode);
            visited[startNode.X, startNode.Y] = true;

            int visitedCount = 0;

            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };

            while (stack.Count > 0)
            {
                Node current = stack.Pop();
                visitedCount++;

                Panel cell = (Panel)gridPanel.GetControlFromPosition(current.X, current.Y);
                if (cell != startPanel && cell != goalPanel)
                {
                    cell.BackColor = Color.Blue;
                }

                if (delay > 0) await Task.Delay(delay);

                if (current.X == goalNode.X && current.Y == goalNode.Y)
                {
                    return (ReconstructPath(current), visitedCount);
                }

                for (int i = 0; i < 4; i++)
                {
                    int nx = current.X + dx[i];
                    int ny = current.Y + dy[i];

                    if (nx >= 0 && nx < gridSize && ny >= 0 && ny < gridSize)
                    {
                        if (mazeGrid[nx, ny] == 0 && !visited[nx, ny])
                        {
                            visited[nx, ny] = true;
                            stack.Push(new Node(nx, ny, current));
                        }
                    }
                }
            }

            return (new List<Node>(), visitedCount);
        }

        private void Cell_MouseDown(object? sender, MouseEventArgs e)
        {
            if (sender is not Panel cell) return;

            if (e.Button == MouseButtons.Left)
            {
                if (cell == startPanel) startPanel = null;
                if (cell == goalPanel) goalPanel = null;

                cell.BackColor = cell.BackColor == Color.Black ? Color.White : Color.Black;
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (cell == startPanel)
                {
                    cell.BackColor = Color.White;
                    startPanel = null;
                }
                else if (cell == goalPanel)
                {
                    cell.BackColor = Color.White;
                    goalPanel = null;
                }
                else
                {
                    if (startPanel == null)
                    {
                        cell.BackColor = Color.Green;
                        startPanel = cell;
                    }
                    else if (goalPanel == null)
                    {
                        cell.BackColor = Color.Red;
                        goalPanel = cell;
                    }
                    else
                    {
                        goalPanel.BackColor = Color.White;
                        cell.BackColor = Color.Red;
                        goalPanel = cell;
                    }
                }
            }
        }
    }

    public class Node
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Node? Parent { get; set; }

        public Node(int x, int y, Node? parent = null)
        {
            X = x;
            Y = y;
            Parent = parent;
        }
    }
}
