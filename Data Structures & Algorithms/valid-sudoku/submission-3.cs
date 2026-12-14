public class Solution {
    public bool IsValidSudoku(char[][] board) {
        //dicts of hash sets
        var rows = new Dictionary<int, HashSet<int>>();
        var cols = new Dictionary<int, HashSet<int>>();
        var squares = new Dictionary<(int,int), HashSet<int>>();

        for(var row = 0; row < board.Length; row++){
            for(var col = 0; col < board[row].Length; col++){
                if(board[row][col] == '.'){
                    continue;
                }

                if(!rows.ContainsKey(row)){
                    rows.Add(row, new HashSet<int>());
                } else if(rows[row].Contains(board[row][col])){
                    return false;
                }

                if(!cols.ContainsKey(col)){
                    cols.Add(col, new HashSet<int>());
                } else if(cols[col].Contains(board[row][col])){
                    return false;
                }

                var squareIndex = (row/3, col/3);

                if(!squares.ContainsKey(squareIndex)){
                    squares.Add(squareIndex, new HashSet<int>());
                } else if(squares[squareIndex].Contains(board[row][col])){
                    return false;
                }

                rows[row].Add(board[row][col]);
                cols[col].Add(board[row][col]);
                squares[squareIndex].Add(board[row][col]);
            }
        }
        return true;
    }
}
