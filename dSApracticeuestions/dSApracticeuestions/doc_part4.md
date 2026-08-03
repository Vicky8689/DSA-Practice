## L_52: Check if Permutation of String is Present in Another

### Problem Name
Permutation in String (Anagram Substring Search)

### Problem Statement
Given two strings `str` and `part`, return true if `str` contains a permutation of `part`. In other words, check if one of `part`'s permutations is a substring of `str`.
- **Input:** String `str` and string `part`.
- **Output:** Boolean indicating if a permutation of `part` exists as a substring in `str`.

### Intuition
A permutation of a string `part` has the exact same character frequencies as `part`. Therefore, the problem reduces to finding a window of length `part.Length` in `str` that has the same character counts as `part`. We can use a sliding window of fixed size `part.Length` and compare character counts.

### Approach
1. Count character frequencies in `part` using a map/dictionary `dict`.
2. Slide a window of size `part.Length` over `str` starting from index `0` to `str.Length - part.Length`.
3. In each window, count the character frequencies in `newdict`.
4. If `dict` and `newdict` are of same size and have identical keys and values, a permutation is found. Return true.
5. If no match is found after sliding the window to the end, return false.

### Step-by-Step Algorithm
1. Store character frequencies of `part` in dictionary `dict`.
2. Set `start = 0`.
3. While `start <= str.Length - part.Length`:
   - Initialize an empty dictionary `newdict`.
   - Loop `i` from 0 to `part.Length - 1`:
     - Add `str[start + i]` to `newdict` (incrementing frequency if exists).
   - If `dict.Count == newdict.Count`:
     - Set `Equal = true`.
     - For each pair in `dict`:
       - If `newdict` does not contain the key or the value doesn't match, set `Equal = false` and break.
     - If `Equal` is true, print "Permutation found" and return true.
   - Increment `start`.
4. Print "Permutation Not found" and return false.

### Dry Run
Input: `str = "ccctltctlltlb"`, `part = "ctl"`.
- `dict = {'c': 1, 't': 1, 'l': 1}`.
- **start = 0:** window `"ccc"` $\rightarrow$ `newdict = {'c': 3}`. Dicts not equal.
- **start = 1:** window `"cct"` $\rightarrow$ `newdict = {'c': 2, 't': 1}`. Dicts not equal.
- **start = 2:** window `"ctl"` $\rightarrow$ `newdict = {'c': 1, 't': 1, 'l': 1}`. Dicts are equal!
- **Output:** Returns `true`

### Time Complexity
$O(N \times M)$ in this implementation, where $N$ is the length of `str` and $M$ is the length of `part`, since we recreate `newdict` of size $M$ at each step.

### Space Complexity
$O(M)$ to store character frequencies.

### Edge Cases
- `part` is longer than `str` (loop won't execute, returns false).
- Single character strings.

### Pattern
Sliding Window / Hashing

### Difficulty
Medium

### Interview Tips
- Mention that this can be optimized to $O(N)$ time by using a sliding window where we only update the frequency dictionary by adding the new incoming character and removing the outgoing character, instead of rebuilding the dictionary at each step.

---

## L_52: Valid Parentheses

### Problem Name
Valid Parentheses

### Problem Statement
Given a string `str` containing just the characters `'('`, `')'`, `'{'`, `'}'`, `'['` and `']'`, determine if the input string is valid.
An input string is valid if:
1. Open brackets must be closed by the same type of brackets.
2. Open brackets must be closed in the correct order.
- **Input:** A string `str` of brackets.
- **Output:** Boolean indicating validity.

### Intuition
A stack is a Last-In-First-Out (LIFO) data structure. Whenever we see an opening bracket, we push it onto the stack. When we see a closing bracket, it must match the most recently opened bracket (which is at the top of the stack). If it matches, we pop it. If it doesn't match, or if the stack is empty when we see a closing bracket, the string is invalid.

### Approach
1. Create a mapping of closing brackets to their corresponding opening brackets: `')' -> '('`, `'}' -> '{'`, `']' -> '['`.
2. Initialize an empty stack of characters.
3. Traverse the string character by character:
   - If it is an opening bracket (`(`, `{`, `[`), push it onto the stack.
   - If it is a closing bracket, check if the stack is empty or if the popped element doesn't match the required opening bracket. If so, return false.
4. After traversing, if the stack is empty, return true; else return false.

### Step-by-Step Algorithm
1. Create dictionary `pairs` mapping closing to opening brackets.
2. Initialize stack `stack`.
3. For each character `c` in `str`:
   - If `c` is `'('`, `'{'`, or `'['`, push `c` onto `stack`.
   - Else if `pairs` contains key `c`:
     - If `stack` count is 0 or `stack.Pop() != pairs[c]`, print "Not Valid String" and return false.
4. Set `valid = (stack.Count == 0)`.
5. Print validity message and return `valid`.

### Dry Run
Input: `str = "{b}[a] [{(z)}] "`
- Characters other than brackets are ignored because they are not opening brackets and do not exist as keys in `pairs`.
- Character `{`: Push to stack. Stack: `['{']`.
- Character `}`: Closing bracket. Stack not empty, Pop `'{'`. Pop matches `{`. Stack: `[]`.
- Character `[`: Push to stack. Stack: `['[']`.
- Character `]`: Closing bracket. Pop matches `[` . Stack: `[]`.
- Character `[`: Push. Stack: `['[']`.
- Character `{`: Push. Stack: `['[', '{']`.
- Character `(`: Push. Stack: `['[', '{', '(']`.
- Character `)`: Closing. Pop matches `(`. Stack: `['[', '{']`.
- Character `}`: Closing. Pop matches `{`. Stack: `['[']`.
- Character `]`: Closing. Pop matches `[`. Stack: `[]`.
- End of string. Stack is empty.
- **Output:** Returns `true`

### Time Complexity
$O(N)$ where $N$ is the length of the string, as we push and pop each character at most once.

### Space Complexity
$O(N)$ in the worst case to store brackets in the stack.

### Edge Cases
- Empty string (valid).
- String containing only opening brackets (invalid).
- Closing brackets before opening brackets (invalid).

### Pattern
Stack

### Difficulty
Easy

### Interview Tips
- Mention that stack is the ideal data structure for nested matching problems due to its LIFO property.

---

## L_53: String Compression

### Problem Name
String Compression

### Problem Statement
Given an array of characters, compress it using the following algorithm:
- Begin with an empty string.
- For each group of consecutive repeating characters, append the character, followed by the group length (only if length is greater than 1).
Return the compressed string.
- **Input:** An array of characters `s`.
- **Output:** The compressed string representation.

### Intuition
We can traverse the character array and count the consecutive occurrences of each character. When the character changes, we append the previous character and its count (if count > 1) to our result, reset the count, and update our tracking character.

### Approach
1. If array length is 0, return `""`.
2. Initialize `StringBuilder sb`. Set `count = 1` and `CurrChar = s[0]`.
3. Loop from index 1 to the end of the array:
   - If `s[i] == CurrChar`, increment `count`.
   - Else:
     - Append `CurrChar` to `sb`.
     - If `count > 1`, append `count` to `sb`.
     - Set `CurrChar = s[i]` and reset `count = 1`.
4. After the loop, append the final `CurrChar` and its `count` (if > 1).
5. Return `sb.ToString()`.

### Step-by-Step Algorithm
1. If `s.Length == 0`, return `""`.
2. Initialize `sb = new StringBuilder()`, `count = 1`, and `CurrChar = s[0]`.
3. Loop `i` from 1 to `s.Length - 1`:
   - If `CurrChar == s[i]`, increment `count`.
   - Else:
     - Append `CurrChar` to `sb`.
     - If `count > 1`, append `count`.
     - Set `CurrChar = s[i]`, and `count = 1`.
4. Append `CurrChar` to `sb`.
5. If `count > 1`, append `count` to `sb`.
6. Return `sb.ToString()`.

### Dry Run
Input: `s = ['a', 'a', 'b', 'b', 'b', 'c', 'd', 'd']`
- Initialize: `CurrChar = 'a'`, `count = 1`.
- **i = 1:** `s[1] = 'a' == 'a'` $\rightarrow$ `count = 2`.
- **i = 2:** `s[2] = 'b' != 'a'` $\rightarrow$ Append `'a'`, append `2` $\rightarrow$ `sb = "a2"`. `CurrChar = 'b'`, `count = 1`.
- **i = 3:** `s[3] = 'b' == 'b'` $\rightarrow$ `count = 2`.
- **i = 4:** `s[4] = 'b' == 'b'` $\rightarrow$ `count = 3`.
- **i = 5:** `s[5] = 'c' != 'b'` $\rightarrow$ Append `'b'`, append `3` $\rightarrow$ `sb = "a2b3"`. `CurrChar = 'c'`, `count = 1`.
- **i = 6:** `s[6] = 'd' != 'c'` $\rightarrow$ Append `'c'` (no count since 1) $\rightarrow$ `sb = "a2b3c"`. `CurrChar = 'd'`, `count = 1`.
- **i = 7:** `s[7] = 'd' == 'd'` $\rightarrow$ `count = 2`.
- **End of Loop:** Append `'d'`, append `2` $\rightarrow$ `sb = "a2b3cd2"`.
- **Output:** `"a2b3cd2"`

### Time Complexity
$O(N)$ where $N$ is the number of characters in the array. We make a single pass.

### Space Complexity
$O(N)$ to store the compressed string representation.

### Edge Cases
- All unique characters (e.g. `['a', 'b', 'c']` $\rightarrow$ `"abc"`).
- All identical characters.

### Pattern
Strings

### Difficulty
Medium

### Interview Tips
- Follow-up: Modify the input array in-place instead of returning a new string, returning the new length of the compressed array.
  - To do this, use a write pointer to write characters and count digits directly back into the input array.

---

## L_53: Longest Substring Without Repeating Characters

### Problem Name
Longest Unique Subsequence / Substring

### Problem Statement
Given a string `s`, find the length of the longest substring without repeating characters.
- **Input:** A string `s`.
- **Output:** The length of the longest unique substring.

### Intuition
We can solve this efficiently using a sliding window approach with a hash map. The window boundaries are defined by `left` and `right` pointers. As we expand the window to the right:
- If we encounter a character that is already present in our window, we must shrink the window from the left by moving the `left` pointer to the right of the previous occurrence of this character.
- We then record the character's new index in our map and update the maximum window length.

### Approach
1. Initialize `max = 0`, `left = 0`.
2. Create a dictionary `dic` to store the last seen index of each character.
3. Iterate `right` from 0 to `s.Length - 1`:
   - If `s[right]` is in `dic` and its recorded index is $\ge$ `left`, update `left = dic[s[right]] + 1`.
   - Update `dic[s[right]] = right`.
   - Calculate window size: `right - left + 1`. Update `max` if this size is greater than `max`.
4. Return `max`.

### Step-by-Step Algorithm
1. Initialize `max = 0`, `left = 0`, and a dictionary `dic`.
2. Loop `right` from 0 to `s.Length - 1`:
   - If `dic` contains `s[right]` and `dic[s[right]] >= left`:
     - Set `left = dic[s[right]] + 1`.
   - Set `dic[s[right]] = right`.
   - Set `max = Math.Max(max, right - left + 1)`.
3. Return `max`.

### Dry Run
Input: `s = "abcabcbb"`
- **right = 0:** `s[0] = 'a'`. `dic = {'a': 0}`. `max = max(0, 0-0+1) = 1`.
- **right = 1:** `s[1] = 'b'`. `dic = {'a': 0, 'b': 1}`. `max = max(1, 1-0+1) = 2`.
- **right = 2:** `s[2] = 'c'`. `dic = {'a': 0, 'b': 1, 'c': 2}`. `max = max(2, 2-0+1) = 3`.
- **right = 3:** `s[3] = 'a'`. `dic['a'] = 0 >= left (0)` $\rightarrow$ `left = 0 + 1 = 1`. `dic['a'] = 3`. `max = max(3, 3-1+1) = 3`.
- **right = 4:** `s[4] = 'b'`. `dic['b'] = 1 >= left (1)` $\rightarrow$ `left = 1 + 1 = 2`. `dic['b'] = 4`. `max = max(3, 4-2+1) = 3`.
- **right = 5:** `s[5] = 'c'`. `dic['c'] = 2 >= left (2)` $\rightarrow$ `left = 2 + 1 = 3`. `dic['c'] = 5`. `max = max(3, 5-3+1) = 3`.
- **right = 6:** `s[6] = 'b'`. `dic['b'] = 4 >= left (3)` $\rightarrow$ `left = 4 + 1 = 5`. `dic['b'] = 6`. `max = max(3, 6-5+1) = 3`.
- **right = 7:** `s[7] = 'b'`. `dic['b'] = 6 >= left (5)` $\rightarrow$ `left = 6 + 1 = 7`. `dic['b'] = 7`. `max = max(3, 7-7+1) = 3`.
- **Output:** Returns `3` ("abc")

### Time Complexity
$O(N)$ where $N$ is the string length. Each character is visited at most twice (once by `right`, once by `left`).

### Space Complexity
$O(U)$ auxiliary space where $U$ is the number of unique characters in the string.

### Edge Cases
- Empty string (returns 0).
- All identical characters (returns 1).

### Pattern
Sliding Window / Hash Map

### Difficulty
Medium

### Interview Tips
- The check `dic[s[right]] >= left` is essential. It ensures we do not slide `left` backwards for characters that occurred before the current window's starting index.

---

## L_54: Print N to 1 Recursively

### Problem Name
Recursion Print N to 1

### Problem Statement
Given an integer $N$, print all numbers from $N$ down to 1 recursively.
- **Input:** Integer `n`.
- **Output:** Prints numbers from `n` to 1.

### Intuition
In recursion, we solve a smaller subproblem. To print from $N$ to 1:
- Print $N$ first.
- Make a recursive call to print from $N-1$ down to 1.
- Base case is when $N = 0$, where we stop.

### Approach
1. **Base Case:** If $n == 0$, return.
2. **Processing:** Print $n$.
3. **Recursive Call:** Call the function with argument $n-1$.

### Step-by-Step Algorithm
1. If `n == 0`, return.
2. Print `n`.
3. Call `PrintNumbern1(n - 1)`.

### Dry Run
Input: `n = 3`.
- `PrintNumbern1(3)`: Prints `3`. Calls `PrintNumbern1(2)`.
- `PrintNumbern1(2)`: Prints `2`. Calls `PrintNumbern1(1)`.
- `PrintNumbern1(1)`: Prints `1`. Calls `PrintNumbern1(0)`.
- `PrintNumbern1(0)`: Base case reached. Returns.
- **Output:**
  `3`
  `2`
  `1`

### Time Complexity
$O(N)$ because there are $N$ recursive calls.

### Space Complexity
$O(N)$ call stack space due to recursion depth.

### Edge Cases
- $n = 0$.

### Pattern
Recursion

### Difficulty
Easy

### Interview Tips
- This problem demonstrates head recursion: printing happens before the recursive call.

---

## L_54: Print 1 to N Recursively

### Problem Name
Recursion Print 1 to N

### Problem Statement
Given an integer $N$, print all numbers from 1 up to $N$ recursively.
- **Input:** Integer `n`.
- **Output:** Prints numbers from 1 to `n`.

### Intuition
To print from 1 to $N$, we want to print the smaller numbers first.
- Make a recursive call to print from 1 up to $N-1$ first.
- After that recursive call returns, print $N$.
- Base case is when $N = 0$.

### Approach
1. **Base Case:** If $n == 0$, return.
2. **Recursive Call:** Call the function with argument $n-1$.
3. **Processing:** Print $n$.

### Step-by-Step Algorithm
1. If `n == 0`, return.
2. Call `PrintNumber1N(n - 1)`.
3. Print `n`.

### Dry Run
Input: `n = 3`.
- `PrintNumber1N(3)`: Calls `PrintNumber1N(2)`.
- `PrintNumber1N(2)`: Calls `PrintNumber1N(1)`.
- `PrintNumber1N(1)`: Calls `PrintNumber1N(0)`.
- `PrintNumber1N(0)`: Base case, returns.
- Resumes `PrintNumber1N(1)`: Prints `1`. Returns.
- Resumes `PrintNumber1N(2)`: Prints `2`. Returns.
- Resumes `PrintNumber1N(3)`: Prints `3`. Returns.
- **Output:**
  `1`
  `2`
  `3`

### Time Complexity
$O(N)$ because we have $N$ recursive calls.

### Space Complexity
$O(N)$ call stack space.

### Edge Cases
- $n = 0$.

### Pattern
Recursion

### Difficulty
Easy

### Interview Tips
- This problem demonstrates tail/backtracking print behavior: printing happens after the recursive call resumes (wind-down phase).

---

## L_54: Sum of First N Numbers

### Problem Name
Recursion Sum of First N Numbers

### Problem Statement
Compute the sum of integers from 1 to $N$ recursively.
- **Input:** Integer `n`.
- **Output:** Returns the sum of first `n` numbers.

### Intuition
The sum of numbers up to $N$ is $N + \text{sum}(N-1)$.
- Base case is when $N = 1$, where the sum is 1.

### Approach
1. **Base Case:** If $n == 1$, return $1$.
2. **Recursive Relationship:** Return `n + SumOfFirstN(n - 1)`.

### Step-by-Step Algorithm
1. If `n == 1`, return `n`.
2. Return `n + SumOfFirstN(n - 1)`.

### Dry Run
Input: `n = 3`.
- `SumOfFirstN(3)` returns `3 + SumOfFirstN(2)`.
- `SumOfFirstN(2)` returns `2 + SumOfFirstN(1)`.
- `SumOfFirstN(1)` returns `1` (base case).
- Calculations: `2 + 1 = 3`, then `3 + 3 = 6`.
- **Output:** Returns `6`

### Time Complexity
$O(N)$ as we make $N$ calls.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- $n = 1$.

### Pattern
Recursion

### Difficulty
Easy

### Interview Tips
- Compare this with the mathematical formula $S = \frac{N(N+1)}{2}$, which calculates the sum in $O(1)$ time and $O(1)$ space.

---

## L_54: Reverse Array using Recursion

### Problem Name
Reverse Array Recursively

### Problem Statement
Reverse an integer array in-place using recursion.
- **Input:** An array `arr`, start index `s`, and end index `e`.
- **Output:** Modifies the array to be reversed.

### Intuition
To reverse an array, we swap the elements at the start `s` and end `e` indices. Then, we recursively solve the remaining subarray by shifting `s` forward and `e` backward. The recursion stops when `s >= e`.

### Approach
1. **Base Case:** If `s >= e`, stop.
2. **Processing:** Swap `arr[s]` and `arr[e]`.
3. **Recursive Call:** Call the function with `s + 1` and `e - 1`.

### Step-by-Step Algorithm
1. If `s >= e`, return.
2. Swap `arr[s]` and `arr[e]`.
3. Call `ReverseArray(arr, s + 1, e - 1)`.

### Dry Run
Input: `arr = [1, 2, 3, 4]`, `s = 0`, `e = 3`.
- Swap `arr[0]` and `arr[3]` $\rightarrow$ `arr = [4, 2, 3, 1]`.
- Call `ReverseArray(arr, 1, 2)`.
- Swap `arr[1]` and `arr[2]` $\rightarrow$ `arr = [4, 3, 2, 1]`.
- Call `ReverseArray(arr, 2, 1)`.
- Base Case: `2 >= 1` $\rightarrow$ Stop.
- **Output:** Array is reversed to `[4, 3, 2, 1]`.

### Time Complexity
$O(N)$ where $N$ is the number of elements in the array (actually $N/2$ swaps).

### Space Complexity
$O(N)$ stack space due to recursion depth.

### Edge Cases
- Odd or even length arrays.
- Single element array.

### Pattern
Recursion / Arrays

### Difficulty
Easy

### Interview Tips
- Show that this recursive algorithm runs in-place, which is efficient, but the call stack overhead makes the iterative two-pointer approach ($O(1)$ space) more practical in production.

---

## L_54: Find Min and Max in Array using Recursion

### Problem Name
Recursive Find Min and Max in Array

### Problem Statement
Find the minimum and maximum values in an array using recursion.
- **Input:** An array `arr`, current scanning `index`, and current values of `min` and `max`.
- **Output:** A tuple containing the `min` and `max` values.

### Intuition
To find the min/max values recursively, we check the element at the current `index` against our running `min` and `max` values. We then make a recursive call to check the rest of the array starting from `index + 1`.

### Approach
1. **Base Case:** If `index >= arr.Length`, return the gathered `(min, max)`.
2. **Processing:**
   - If `arr[index] > max`, update `max = arr[index]`.
   - If `arr[index] < min`, update `min = arr[index]`.
3. **Recursive Call:** Return `ArrayMinMax(arr, index + 1, min, max)`.

### Step-by-Step Algorithm
1. If `index >= arr.Length`, return `(min, max)`.
2. If `arr[index] > max`, set `max = arr[index]`.
3. If `arr[index] < min`, set `min = arr[index]`.
4. Return `ArrayMinMax(arr, index + 1, min, max)`.

### Dry Run
Input: `arr = [2, 3, 1]`, `index = 0`, `min = int.MaxValue`, `max = int.MinValue`.
- **index = 0:** `arr[0] = 2`. `max = 2`, `min = 2`. Call `(arr, 1, 2, 2)`.
- **index = 1:** `arr[1] = 3`. `max = 3`, `min = 2`. Call `(arr, 2, 2, 3)`.
- **index = 2:** `arr[2] = 1`. `max = 3`, `min = 1`. Call `(arr, 3, 1, 3)`.
- **index = 3:** `3 >= 3` $\rightarrow$ returns `(1, 3)`.
- **Output:** `(min: 1, max: 3)`

### Time Complexity
$O(N)$ as we scan each element once.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Array of size 1.

### Pattern
Recursion / Arrays

### Difficulty
Easy

### Interview Tips
- Mention that this algorithm demonstrates passing states (running min and max values) down the recursion tree.

---

## L_54: Recursive Binary Search

### Problem Name
Recursive Binary Search

### Problem Statement
Perform Binary Search on a sorted array recursively. Return true if the target is found, otherwise false.
- **Input:** Sorted array `arr`, start index `s`, end index `e`, and `target`.
- **Output:** Boolean indicating if target is present.

### Intuition
This is the recursive formulation of Binary Search. We calculate `mid`, check if `arr[mid] == target`. If not, we adjust the start or end index and recursively call the search on the left or right half.

### Approach
1. Compute `mid = s + (e - s) / 2`.
2. **Base Case:** If `s >= e`, return false (Wait! If `s == e`, we still check `arr[mid]`. So if `arr[mid] == target` we return true, else we return false).
3. If `arr[mid] == target`, return true.
4. If `arr[mid] > target`, change boundary and call `BinarySearch(arr, s, mid - 1, target)`.
5. Else, call `BinarySearch(arr, mid + 1, e, target)`.
*(Note: The implementation in the code has a reversed boundary update, but we write the standard logical steps).*

### Step-by-Step Algorithm
1. Compute `mid = s + (e - s) / 2`.
2. If `s >= e`, return false.
3. If `arr[mid] == target`, return true.
4. If `arr[mid] > target`, set `e = mid - 1` (or `s = mid + 1` as per the code's specific line).
5. Else, set `s = mid + 1` (or `e = mid - 1`).
6. Return `BinarySearch(arr, s, e, target)`.

### Dry Run
Input: `arr = [2]`, `s = 0`, `e = 1`, `target = 0`.
- **Call 1:** `mid = 0`. `s = 0 < e = 1`. `arr[0] = 2 != 0`.
  - In code: `arr[0] = 2 > 0` $\rightarrow$ set `s = mid + 1 = 1`.
  - Recurse: `BinarySearch(arr, 1, 1, 0)`.
- **Call 2:** `mid = 1`. `s = 1 >= e = 1`. Base case hit $\rightarrow$ Returns `false`.
- **Output:** Returns `false`

### Time Complexity
$O(\log N)$ as the range is halved at each recursion level.

### Space Complexity
$O(\log N)$ stack space due to recursive call stack.

### Edge Cases
- Target not present.
- Array with single element.

### Pattern
Recursion / Binary Search

### Difficulty
Easy

### Interview Tips
- In a real interview, prefer the iterative version of binary search because it consumes $O(1)$ space, avoiding stack overflow risk for large arrays.
