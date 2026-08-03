## L_54: Occurrences of Target in Array

### Problem Name
Count Occurrences recursively

### Problem Statement
Given an array `arr` and a target value `target`, count the number of times `target` appears in the array using recursion.
- **Input:** An array `arr`, starting `index`, `target`, and running count `ans`.
- **Output:** Returns the total occurrences of `target` in the array.

### Intuition
To count occurrences recursively:
- Check if the element at the current `index` matches the `target`. If it matches, increment the running count `ans`.
- Recursively call the function for the remaining elements starting from `index + 1`.
- Return the accumulated count when the boundary of the array is reached.

### Approach
1. **Base Case:** If `index >= arr.Length`, return the accumulated count `ans`.
2. **Processing:** If `arr[index] == target`, increment `ans`.
3. **Recursive Call:** Call `OccuranceOfTarget(arr, index + 1, target, ans)`.

### Step-by-Step Algorithm
1. If `arr.Length <= index`, return `ans`.
2. If `arr[index] == target`, increment `ans`.
3. Return `OccuranceOfTarget(arr, index + 1, target, ans)`.

### Dry Run
Input: `arr = [2, 3, 1, 2]`, `index = 0`, `target = 2`, `ans = 0`.
- **index = 0:** `arr[0] = 2 == 2` $\rightarrow$ `ans = 1`. Call `(arr, 1, 2, 1)`.
- **index = 1:** `arr[1] = 3 != 2` $\rightarrow$ `ans = 1`. Call `(arr, 2, 2, 1)`.
- **index = 2:** `arr[2] = 1 != 2` $\rightarrow$ `ans = 1`. Call `(arr, 3, 2, 1)`.
- **index = 3:** `arr[3] = 2 == 2` $\rightarrow$ `ans = 2`. Call `(arr, 4, 2, 2)`.
- **index = 4:** `4 >= 4` $\rightarrow$ returns `ans = 2`.
- **Output:** Returns `2`

### Time Complexity
$O(N)$ because we traverse each element of the array of size $N$ once.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Target not present in the array (returns 0).
- Empty array.

### Pattern
Recursion / Arrays

### Difficulty
Easy

### Interview Tips
- Mention that this is a linear recursion pattern, equivalent to a simple single-pass loop.

---

## L_54: Print Digits / Reverse Number

### Problem Name
Reverse Number / Digits Recursively

### Problem Statement
Given an integer `n`, reverse its digits and return the reversed number recursively.
- **Input:** An integer `n`, and helper variables `i` and `ans`.
- **Output:** The integer containing reversed digits.

### Intuition
To reverse a number:
- We can extract the last digit using modulo 10 (`n % 10`).
- Append this digit to our running reversed number `ans` by shifting `ans` left by one decimal place (`ans * 10`).
- Recurse on the remaining quotient `n / 10` until the number becomes 0.

### Approach
1. **Base Case:** If `n <= 0`, return `ans`.
2. **Processing:** Update `ans = ans * 10 + (n % 10)`.
3. **Recursive Call:** Call `printDigit(n / 10, i + 1, ans)`.

### Step-by-Step Algorithm
1. If `n <= 0`, return `ans`.
2. Set `ans = ans * 10 + (n % 10)`.
3. Return `printDigit(n / 10, i + 1, ans)`.

### Dry Run
Input: `n = 123`, `ans = 0`.
- **Call 1:** `n = 123`. `ans = 0 * 10 + 3 = 3`. Call `printDigit(12, 1, 3)`.
- **Call 2:** `n = 12`. `ans = 3 * 10 + 2 = 32`. Call `printDigit(1, 2, 32)`.
- **Call 3:** `n = 1`. `ans = 32 * 10 + 1 = 321`. Call `printDigit(0, 3, 321)`.
- **Call 4:** `n = 0 <= 0` $\rightarrow$ returns `321`.
- **Output:** Returns `321`

### Time Complexity
$O(\log_{10} N)$ since the number of digits in $N$ is proportional to $\log_{10} N$.

### Space Complexity
$O(\log_{10} N)$ call stack space.

### Edge Cases
- Single digit numbers.
- Multiples of 10 (trailing zeros will become leading zeros, e.g. 120 becomes 21).

### Pattern
Recursion / Mathematics

### Difficulty
Easy

### Interview Tips
- Mention how recursion unwinds. In this code, it passes the state forwards (`ans`), which is a tail-recursive pattern.

---

## L_56: Climbing Stairs

### Problem Name
Climbing Stairs

### Problem Statement
You are climbing a staircase. It takes $n$ steps to reach the top. Each time you can either climb 1 or 2 steps. In how many distinct ways can you climb to the top?
- **Input:** An integer `n`.
- **Output:** Total number of distinct ways to climb to the top.

### Intuition
To reach step $n$, you must have come from either step $n-1$ or step $n-2$. Therefore, the total number of ways to reach step $n$ is the sum of the ways to reach step $n-1$ and step $n-2$. This is the classic Fibonacci recurrence: $F(n) = F(n-1) + F(n-2)$.
- Base cases:
  - If $n = 0$, there is 1 way (standing at the start).
  - If $n = 1$, there is 1 way (climbing 1 step).

### Approach
1. **Base Cases:** If $n == 0$ or $n == 1$, return 1.
2. **Recursive Steps:** Compute `ans = ClimbingStairs(n - 1) + ClimbingStairs(n - 2)`.
3. Return `ans`.

### Step-by-Step Algorithm
1. If `n == 0` or `n == 1`, return 1.
2. Return `ClimbingStairs(n - 1) + ClimbingStairs(n - 2)`.

### Dry Run
Input: `n = 3`.
- `ClimbingStairs(3)` calls `ClimbingStairs(2)` and `ClimbingStairs(1)`.
- `ClimbingStairs(2)` calls `ClimbingStairs(1)` and `ClimbingStairs(0)`.
- Base values: `ClimbingStairs(1) = 1`, `ClimbingStairs(0) = 1`.
- Therefore, `ClimbingStairs(2) = 1 + 1 = 2`.
- Since `ClimbingStairs(1) = 1`, we get `ClimbingStairs(3) = 2 + 1 = 3`.
- **Output:** Returns `3` (ways: `1+1+1`, `1+2`, `2+1`).

### Time Complexity
$O(2^N)$ in this naive recursive approach because each call branches into two more calls.

### Space Complexity
$O(N)$ call stack space due to recursion depth.

### Edge Cases
- $n = 0$ or $n = 1$.

### Pattern
Recursion / Dynamic Programming (Fibonacci)

### Difficulty
Medium (due to optimization requirements)

### Interview Tips
- Point out that this naive recursive solution has an exponential time complexity $O(2^N)$ due to redundant computations (e.g. `ClimbingStairs(1)` is calculated multiple times).
- Follow-up: Optimize it using memoization (Top-down DP) to $O(N)$ time and $O(N)$ space, or using tabulation (Bottom-up DP) to $O(N)$ time and $O(1)$ space.

---

## L_59: Subsequences of a String

### Problem Name
All Subsequences of a String

### Problem Statement
Given a string `str`, find all its subsequences. A subsequence is a sequence that can be derived from the string by deleting some or no elements without changing the order of the remaining elements.
- **Input:** A string `str`.
- **Output:** A list containing all subsequences of `str` (excluding the empty subsequence in the final result, or as specified).

### Intuition
For each character in the string, we have two choices:
1. **Include** the character in our current subsequence.
2. **Exclude** the character from our current subsequence.
By branching on these two choices at each character index, we can generate all $2^N$ possible subsequences.

### Approach
1. Initialize an empty list `ans`.
2. Start the helper function `Solve` with index 0 and an empty string `word`.
3. In `Solve`:
   - If the index matches the string length, we have made a decision for all characters. If `word` is not empty, add it to `ans` and return.
   - **Include Branch:** Recurse with index `index + 1` and `word + str[index]`.
   - **Exclude Branch:** Recurse with index `index + 1` and `word`.

### Step-by-Step Algorithm
1. Initialize `ans` list.
2. Call `Solve(str, 0, "", ans)`.
3. Inside `Solve(str, index, word, ans)`:
   - If `str.Length <= index`:
     - If `word.Length > 0`, add `word` to `ans`.
     - Return `ans`.
   - Call `Solve(str, index + 1, word + str[index], ans)` (Include).
   - Call `Solve(str, index + 1, word, ans)` (Exclude).
4. Return `ans`.

### Dry Run
Input: `str = "abc"`
- Call `Solve("abc", 0, "")`:
  - Include `'a'`: Call `(1, "a")`
    - Include `'b'`: Call `(2, "ab")`
      - Include `'c'`: Call `(3, "abc")` $\rightarrow$ Base case: Add `"abc"`.
      - Exclude `'c'`: Call `(3, "ab")` $\rightarrow$ Base case: Add `"ab"`.
    - Exclude `'b'`: Call `(2, "a")`
      - Include `'c'`: Call `(3, "ac")` $\rightarrow$ Base case: Add `"ac"`.
      - Exclude `'c'`: Call `(3, "a")` $\rightarrow$ Base case: Add `"a"`.
  - Exclude `'a'`: Call `(1, "")`
    - Include `'b'`: Call `(2, "b")`
      - Include `'c'`: Call `(3, "bc")` $\rightarrow$ Base case: Add `"bc"`.
      - Exclude `'c'`: Call `(3, "b")` $\rightarrow$ Base case: Add `"b"`.
    - Exclude `'b'`: Call `(2, "")`
      - Include `'c'`: Call `(3, "c")` $\rightarrow$ Base case: Add `"c"`.
      - Exclude `'c'`: Call `(3, "")` $\rightarrow$ Base case: Empty, skip.
- **Output:** `["abc", "ab", "ac", "a", "bc", "b", "c"]`

### Time Complexity
$O(2^N)$ where $N$ is the length of the string, since there are $2^N$ subsequences and we spend $O(N)$ copying each subsequence.

### Space Complexity
$O(N)$ call stack space due to recursion depth.

### Edge Cases
- Empty string.
- String with all identical characters.

### Pattern
Recursion / Backtracking / Subsets

### Difficulty
Medium

### Interview Tips
- Mention that this include/exclude pattern is standard for generating subsets, combinations, and subsequences.

---

## L_60: House Robber

### Problem Name
House Robber (Max Robbery Amount)

### Problem Statement
You are a professional robber planning to rob houses along a street. Each house has a certain amount of money stashed, the only constraint stopping you from robbing each of them is that adjacent houses have security systems connected and it will automatically contact the police if two adjacent houses were broken into on the same night. Find the maximum amount of money you can rob tonight without alerting the police.
- **Input:** An array `arr` of house values.
- **Output:** The maximum money you can rob.

### Intuition
For each house at index `i`, we have two options:
1. **Rob this house:** We gain `arr[i]` money, and we must skip the next house, meaning we recurse at index `i + 2`.
2. **Skip this house:** We gain no money from this house, and we can rob the next house, meaning we recurse at index `i + 1`.
We want to maximize the money obtained, so we return the maximum of these two decisions.

### Approach
1. Recursion starts at index 0 with current sum `max = 0`.
2. **Base Case:** If `index >= arr.Length`, return the accumulated `max`.
3. **Include (Rob) Branch:** `enc = Solve(arr, index + 2, max + arr[index])`.
4. **Exclude (Skip) Branch:** `exc = Solve(arr, index + 1, max)`.
5. Return the maximum: `Math.Max(enc, exc)`.

### Step-by-Step Algorithm
1. Call `MaxRobberAmountSolve(arr, 0, 0)`.
2. Inside `MaxRobberAmountSolve(arr, index, max)`:
   - If `index >= arr.Length`, return `max`.
   - Set `enc = MaxRobberAmountSolve(arr, index + 2, max + arr[index])`.
   - Set `exc = MaxRobberAmountSolve(arr, index + 1, max)`.
   - Return `Math.Max(enc, exc)`.

### Dry Run
Input: `arr = [1, 2, 3, 1]`
- **index = 0:**
  - Option 1 (Rob 0): gain 1, call `(index = 2, max = 1)`
    - **index = 2:**
      - Option 1 (Rob 2): gain 3, call `(index = 4, max = 4)` $\rightarrow$ Base case: return 4.
      - Option 2 (Skip 2): call `(index = 3, max = 1)`
        - **index = 3:**
          - Option 1 (Rob 3): gain 1, call `(index = 5, max = 2)` $\rightarrow$ Base case: return 2.
          - Option 2 (Skip 3): call `(index = 4, max = 1)` $\rightarrow$ Base case: return 1.
        - returns `max(2, 1) = 2`.
    - returns `max(4, 2) = 4`.
  - Option 2 (Skip 0): call `(index = 1, max = 0)`
    - **index = 1:**
      - Option 1 (Rob 1): gain 2, call `(index = 3, max = 2)`
        - **index = 3:** returns `max(3, 2) = 3` (from robbing 3 vs skipping 3).
      - Option 2 (Skip 1): call `(index = 2, max = 0)` $\rightarrow$ returns 3.
    - returns 3.
- Final return `max(4, 3) = 4` (Robs house 0 and house 2).
- **Output:** Returns `4`

### Time Complexity
$O(2^N)$ in naive recursion due to branching.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- No houses.
- Single house.

### Pattern
Recursion / Dynamic Programming

### Difficulty
Medium

### Interview Tips
- Follow-up: Optimize this recursive solution using memoization or DP to reduce time complexity to $O(N)$ and space complexity to $O(1)$.

---

## L_61: Coin Change II

### Problem Name
Coin Change II (Number of Ways to Make Amount)

### Problem Statement
Given an integer `amount` and an array of integers `coins` representing coin denominations. Return the number of combinations that make up that amount. You have an infinite number of each kind of coin.
- **Input:** An integer `amount` and an array `coins`.
- **Output:** The number of combinations to create `amount`.

### Intuition
For each coin at a given `index`:
- We can **include** the coin: subtract the coin's value from `amount`. Since we can reuse the same coin, we keep the search index at `index`.
- We can **exclude** the coin: do not subtract from `amount`, and move to the next coin denomination by incrementing to `index + 1`.
The total number of ways is the sum of these two options.

### Approach
1. **Base Cases:**
   - If `amount == 0`, we successfully made the amount. Return 1.
   - If `amount < 0`, the sum exceeded the amount. Return 0.
   - If `index >= coins.Length`, no more coins are left to choose from. Return 0.
2. **Inclusion:** `include = Solve(amount - coins[index], coins, index)`.
3. **Exclusion:** `exclude = Solve(amount, coins, index + 1)`.
4. Return `include + exclude`.

### Step-by-Step Algorithm
1. Call `WayToCreatCoinSolve(amount, coins, 0)`.
2. Inside `WayToCreatCoinSolve(amount, coins, index)`:
   - If `amount == 0`, return 1.
   - If `amount < 0`, return 0.
   - If `coins.Length <= index`, return 0.
   - Set `include = WayToCreatCoinSolve(amount - coins[index], coins, index)`.
   - Set `exclude = WayToCreatCoinSolve(amount, coins, index + 1)`.
   - Return `include + exclude`.

### Dry Run
Input: `amount = 5`, `coins = [1, 2, 5]`.
- converges to counting combinations: `[1,1,1,1,1]`, `[1,1,1,2]`, `[1,2,2]`, `[5]`.
- **Output:** Returns `4`

### Time Complexity
$O(2^{\text{amount} / \text{minCoin}})$ in the worst-case naive recursion, which is exponential.

### Space Complexity
$O(\text{amount} / \text{minCoin})$ stack space.

### Edge Cases
- `amount = 0` (returns 1).
- Cannot form the amount (returns 0).

### Pattern
Recursion / Dynamic Programming

### Difficulty
Medium

### Interview Tips
- This is a classic unbounded knapsack variation. Emphasize that memoization or tabulation is required in interviews to optimize this from exponential to $O(\text{amount} \times C)$ time.

---

## L_65: Jump Game

### Problem Name
Jump Game (Can Reach End)

### Problem Statement
Given an integer array `nums` where each element represents your maximum jump length at that position. Determine if you can reach the last index starting from index 0.
- **Input:** An array `nums` of jump capacities.
- **Output:** True if the last index is reachable; otherwise, false.

### Intuition
Instead of starting from index 0 and searching forward (which requires backtracking), we can work backwards from the target index. Let the last index be our `goal`.
For any index $i$ (traversing from right to left):
- If we can jump from $i$ to or past our current `goal` (i.e. `nums[i] + i >= goal`), then index $i$ becomes our new `goal`.
- By the time we reach index 0, if the `goal` has shifted all the way to 0, it means there is a valid path from the beginning to the end.

### Approach
1. Set `goal = nums.Length - 1`.
2. Loop $i$ from `nums.Length - 2` down to 0:
   - If `nums[i] + i >= goal`, update `goal = i`.
3. Return `goal == 0`.

### Step-by-Step Algorithm
1. Initialize `goal = nums.Length - 1`.
2. Loop `i` from `nums.Length - 2` down to 0:
   - If `nums[i] + i >= goal`:
     - Set `goal = i`.
3. Return `goal == 0`.

### Dry Run
Input: `nums = [2, 3, 1, 1, 4]`
- `goal = 4`.
- **i = 3:** `nums[3] + 3 = 1 + 3 = 4 >= 4` $\rightarrow$ `goal = 3`.
- **i = 2:** `nums[2] + 2 = 1 + 2 = 3 >= 3` $\rightarrow$ `goal = 2`.
- **i = 1:** `nums[1] + 1 = 3 + 1 = 4 >= 2` $\rightarrow$ `goal = 1`.
- **i = 0:** `nums[0] + 0 = 2 + 0 = 2 >= 1` $\rightarrow$ `goal = 0`.
- Loop finishes. `goal == 0` is True.
- **Output:** Returns `true`

### Time Complexity
$O(N)$ since we make a single reverse pass through the array.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Single element array (always true).
- Multiple zeros in the array (e.g. `[3, 2, 1, 0, 4]`).

### Pattern
Greedy / Arrays

### Difficulty
Medium

### Interview Tips
- Explain both the recursive backtracking approach ($O(2^N)$ time), DP ($O(N^2)$ time), and this optimal greedy approach ($O(N)$ time, $O(1)$ space) to show a progression of analytical thinking.

---

## L_70: Permutation of a String (Method 1)

### Problem Name
Permutations of String (Substring Extraction Method)

### Problem Statement
Given a string `s`, return all possible permutations of its characters.
- **Input:** A string `s`.
- **Output:** A list containing all permutations.

### Intuition
To generate permutations:
- Choose one character `cur` from the remaining characters of the string.
- Append `cur` to our output string `op`.
- Recurse with the remaining string (excluding `cur`) to build the rest of the permutation.
- Base case is when the remaining string is empty, meaning all characters have been used.

### Approach
1. Initialize an empty list `ans`.
2. Call `Solve` with input `s` and empty string `op`.
3. In `Solve`:
   - If the input string is empty, we have formed a complete permutation. Add `op` to `ans` and return.
   - For each character at index $i$ in the input string:
     - Set `cur = str[i]`.
     - Form the remaining string by removing the character: `str.Substring(0, i) + str.Substring(i + 1)`.
     - Recurse: `Solve(remaining, op + cur, ans)`.

### Step-by-Step Algorithm
1. Initialize `ans` list.
2. Call `Solve(s, "", ans)`.
3. Inside `Solve(str, op, ans)`:
   - If `str.Length == 0`, add `op` to `ans` and return.
   - Loop `i` from 0 to `str.Length - 1`:
     - Set `cur = str[i]`.
     - Call `Solve(str.Substring(0, i) + str.Substring(i + 1), op + cur, ans)`.
4. Return `ans`.

### Dry Run
Input: `s = "abc"`
- `Solve("abc", "", ans)`:
  - **i = 0:** `cur = 'a'`, remaining = `"bc"`. Call `Solve("bc", "a", ans)`:
    - **i = 0:** `cur = 'b'`, remaining = `"c"`. Call `Solve("c", "ab", ans)`:
      - **i = 0:** `cur = 'c'`, remaining = `""`. Call `Solve("", "abc", ans)` $\rightarrow$ Add `"abc"`.
    - **i = 1:** `cur = 'c'`, remaining = `"b"`. Call `Solve("b", "ac", ans)` $\rightarrow$ Add `"acb"`.
  - **i = 1:** `cur = 'b'`, remaining = `"ac"`. Call `Solve("ac", "b", ans)`:
    - ... yields `"bac"` and `"bca"`.
  - **i = 2:** `cur = 'c'`, remaining = `"ab"`. Call `Solve("ab", "c", ans)`:
    - ... yields `"cab"` and `"cba"`.
- **Output:** `["abc", "acb", "bac", "bca", "cab", "cba"]`

### Time Complexity
$O(N! \times N)$ where $N$ is the string length. There are $N!$ permutations and string slicing takes $O(N)$ time.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Empty string.
- Characters repeated.

### Pattern
Recursion / Backtracking

### Difficulty
Medium

### Interview Tips
- Mention that this method creates new substrings at each level. In interviews, an in-place swapping approach is usually preferred because it uses less memory.

---

## L_38: Letter Combinations of a Phone Number

### Problem Name
Letter Combinations of a Phone Number (Phone Keypad)

### Problem Statement
Given a string containing digits from `2-9` inclusive, return all possible letter combinations that the number could represent. Map digits to letters as on a phone keypad:
- `'2' -> "abc", '3' -> "def", '4' -> "ghi", '5' -> "jkl", '6' -> "mno", '7' -> "pqrs", '8' -> "tuv", '9' -> "wxyz"`.
- **Input:** A string of digits `num`.
- **Output:** A list of all possible letter combinations.

### Intuition
This is a classic backtracking combination problem.
For each digit at index `i`, we find its mapped letter string. We loop through each letter in this mapping, append it to our temporary combination string `op`, and recurse for the next digit index `i + 1`. After recursing, we backtrack by removing the letter we appended to explore other paths.

### Approach
1. Create a keypad mapping index array: `key = ["", "", "abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"]`.
2. Initialize an empty list `ans`.
3. Run recursive helper `Solve(num, 0, "", ans, key)`.
4. In `Solve`:
   - If `i >= num.Length`, a valid combination is formed. Add `op` to `ans` and return.
   - Find the mapped letters for the current digit: `letters = key[num[i] - '0']`.
   - Loop through each character `c` in `letters`:
     - Append `c` to `op`.
     - Recurse: `Solve(num, i + 1, op, ans, key)`.
     - Backtrack: Remove the last character from `op`.

### Step-by-Step Algorithm
1. Initialize `ans` list, `op = ""`.
2. Define `key` mapping array.
3. Call `Solve(num, 0, op, ans, key)`.
4. Inside `Solve(num, i, op, ans, key)`:
   - If `i >= num.Length`, add `op` to `ans` and return.
   - Set `currentDigit = num[i] - '0'`.
   - Set `mapping = key[currentDigit]`.
   - For `k` from 0 to `mapping.Length - 1`:
     - Call `Solve(num, i + 1, op + mapping[k], ans, key)`.
5. Return `ans`.

### Dry Run
Input: `num = "23"`
- `Solve("23", 0, "")`: Digit at index 0 is '2' $\rightarrow$ letters are `"abc"`.
  - Append `'a'`, call `Solve("23", 1, "a")`: Digit at index 1 is '3' $\rightarrow$ letters are `"def"`.
    - Append `'d'`, call `(2, "ad")` $\rightarrow$ Add `"ad"`. Backtrack.
    - Append `'e'`, call `(2, "ae")` $\rightarrow$ Add `"ae"`. Backtrack.
    - Append `'f'`, call `(2, "af")` $\rightarrow$ Add `"af"`. Backtrack.
  - Backtrack. Append `'b'`, call `Solve("23", 1, "b")`:
    - ... yields `"bd"`, `"be"`, `"bf"`.
  - Backtrack. Append `'c'`, call `Solve("23", 1, "c")`:
    - ... yields `"cd"`, `"ce"`, `"cf"`.
- **Output:** `["ad", "ae", "af", "bd", "be", "bf", "cd", "ce", "cf"]`

### Time Complexity
$O(4^N \times N)$ where $N$ is the number of digits. In the worst case (digits like 7 and 9 have 4 letters), we make $4^N$ combinations, each of length $N$.

### Space Complexity
$O(N)$ call stack space due to recursion depth.

### Edge Cases
- Empty input string (should return empty list).

### Pattern
Recursion / Backtracking

### Difficulty
Medium

### Interview Tips
- Explain the backtracking step clearly. Removing the last character is necessary because the string builder is shared across recursions, allowing us to restore state and try the next branch.

---

## L39: String Permutations by Swapping

### Problem Name
Permutations of String (In-place Swapping)

### Problem Statement
Given a string `str`, return all permutations of its characters using an in-place swapping algorithm.
- **Input:** A string `str`.
- **Output:** A list containing all permutations.

### Intuition
Instead of slicing and creating new substrings, we can generate permutations in-place by swapping characters.
For a starting index `i`, we swap the character at index `i` with each character from index `i` to the end of the string. We then recurse on index `i + 1`. This fixes the character at `i` and permutes the rest. After the recursion returns, we swap the characters back to restore the original string (backtrack) and move to the next choice.

### Approach
1. Initialize an empty list `ans`.
2. Define a swap helper `SwapString(op, i, p)` which swaps characters at indices `i` and `p`.
3. Call `solove(str, str, ans, 0)`.
4. In `solove(str, op, ans, i)`:
   - If `i >= op.Length`, we have fixed all positions. Add the permuted string `op` to `ans` and return.
   - For `p` from `i` to `op.Length - 1`:
     - Swap `op = SwapString(op, i, p)`.
     - Recurse: `solove(str, op, ans, i + 1)`.
     - Swapping back is handled implicitly in this code by reassignment or explicitly.

### Step-by-Step Algorithm
1. Initialize `ans` list.
2. Call `solove(str, str, ans, 0)`.
3. Inside `solove(str, op, ans, i)`:
   - If `i >= op.Length`, add `op` to `ans` and return.
   - For `p` from `i` to `op.Length - 1`:
     - Set `op = SwapString(op, i, p)`.
     - Call `solove(str, op, ans, i + 1)`.
4. Return `ans`.

### Dry Run
Input: `str = "abc"`
- `solove("abc", "abc", ans, 0)`:
  - **p = 0:** swap index 0 and 0. `op = "abc"`. Call `solove(..., 1)`:
    - **p = 1:** swap index 1 and 1. `op = "abc"`. Call `solove(..., 2)` $\rightarrow$ Add `"abc"`.
    - **p = 2:** swap index 1 and 2. `op = "acb"`. Call `solove(..., 2)` $\rightarrow$ Add `"acb"`.
  - **p = 1:** swap index 0 and 1. `op = "bac"`. Call `solove(..., 1)`:
    - **p = 1:** swap index 1 and 1. `op = "bac"`. Call `solove(..., 2)` $\rightarrow$ Add `"bac"`.
    - **p = 2:** swap index 1 and 2. `op = "bca"`. Call `solove(..., 2)` $\rightarrow$ Add `"bca"`.
  - ... and so on.
- **Output:** `["abc", "acb", "bac", "bca", "cab", "cba"]`

### Time Complexity
$O(N! \times N)$ where $N$ is the length of the string.

### Space Complexity
$O(N)$ call stack space.

### Edge Cases
- Empty string.

### Pattern
Recursion / Backtracking

### Difficulty
Medium

### Interview Tips
- Contrast this swapping method with the substring slicing method. Swapping is generally more efficient because it works on a single character array buffer (if implemented with array), reducing string allocation overhead.
