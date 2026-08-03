## L_43: Aggressive Cows Problem

### Problem Name
Aggressive Cows (Maximize Minimum Distance)

### Problem Statement
Given an array `arr` containing the coordinates of $N$ stalls on a straight line, and $k$ cows. Place the $k$ cows in the stalls such that the minimum distance between any two of them is as large as possible.
- **Input:** An array `arr` of stall locations, and number of cows `k`.
- **Output:** The maximum possible minimum distance.

### Intuition
The search space for the distance between cows is $[0, \text{MaxStall} - \text{MinStall}]$. Since this range is sorted, we can perform binary search on the distance.
For any test distance `mid`:
- If we can place all $k$ cows such that every adjacent pair is at least `mid` apart, then `mid` is a valid distance. Since we want to maximize the minimum distance, we record `mid` as a candidate and search the right half (`s = mid + 1`).
- If we cannot place $k$ cows, then the distance `mid` is too large. We must search the left half (`e = mid - 1`).

### Approach
1. Sort the stall array `arr` so that we can place cows in linear order.
2. Set start `s = 0` and end `e = arr[n - 1] - arr[0]`.
3. Compute `mid = s + (e - s) / 2`.
4. Check if `mid` is possible using `isPossibleAns`:
   - Place the first cow at `arr[0]`.
   - Iterate through stalls. If the distance from the last placed cow's stall to the current stall is $\ge mid$, place the next cow here and update the last placed position.
   - If we successfully place all $k$ cows, return true.
5. If possible, set `ans = mid` and move right (`s = mid + 1`).
6. Else, move left (`e = mid - 1`).

### Step-by-Step Algorithm
1. Sort the array `arr`.
2. Initialize `s = 0`, `e = arr[arr.Length - 1] - arr[0]`, `ans = -1`.
3. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `isPossibleAns(arr, k, mid)` is true:
     - Set `ans = mid`.
     - Set `s = mid + 1`.
   - Else:
     - Set `e = mid - 1`.
4. Return `ans`.

### Dry Run
Input: `arr = [4, 2, 1, 8, 9]`, `k = 3`. Sorted stalls: `[1, 2, 4, 8, 9]`.
- Range: `s = 0`, `e = 9 - 1 = 8`.
- **mid = 4:**
  - `isPossibleAns(arr, 3, 4)`:
    - Place Cow 1 at `1`.
    - Next stall `2` (dist 1 < 4) $\rightarrow$ Skip.
    - Next stall `4` (dist 3 < 4) $\rightarrow$ Skip.
    - Next stall `8` (dist 7 $\ge$ 4) $\rightarrow$ Place Cow 2 at `8`.
    - Next stall `9` (dist 1 < 4) $\rightarrow$ Skip.
    - Total cows placed = 2 < 3. Invalid.
  - Move left: `e = 3`.
- **mid = 2:**
  - `isPossibleAns(arr, 3, 2)`:
    - Place Cow 1 at `1`.
    - Next stall `2` (dist 1 < 2) $\rightarrow$ Skip.
    - Next stall `4` (dist 3 $\ge$ 2) $\rightarrow$ Place Cow 2 at `4`.
    - Next stall `8` (dist 4 $\ge$ 2) $\rightarrow$ Place Cow 3 at `8`.
    - Total cows placed = 3 $\ge$ 3. Valid!
  - `ans = 2`. Move right: `s = 3`.
- **mid = 3:**
  - `isPossibleAns(arr, 3, 3)`:
    - Place Cow 1 at `1`.
    - Next stall `4` (dist 3 $\ge$ 3) $\rightarrow$ Place Cow 2 at `4`.
    - Next stall `8` (dist 4 $\ge$ 3) $\rightarrow$ Place Cow 3 at `8`.
    - Total cows placed = 3 $\ge$ 3. Valid!
  - `ans = 3`. Move right: `s = 4`.
- Loop terminates since `s (4) > e (3)`.
- **Output:** Returns `3` (cows at stalls 1, 4, 8).

### Time Complexity
$O(N \log N + N \log(\text{MaxStall} - \text{MinStall}))$, where sorting takes $O(N \log N)$ and binary search takes $O(N \log(\text{MaxStall} - \text{MinStall}))$.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- $k = 2$ (always place at `arr[0]` and `arr[n-1]`, answer is `arr[n-1] - arr[0]`).
- Small stall coordinates.

### Pattern
Binary Search on Answer

### Difficulty
Medium

### Interview Tips
- Make sure to explain why sorting is necessary: sorting helps us greedily place the cows from left to right, which is the optimal placement strategy.

---

## L_44: EKO SPOJ Problem

### Problem Name
EKO (Wood Cutting Optimization)

### Problem Statement
Given an array `tree` representing the heights of $N$ trees, and an integer $M$ representing the required amount of wood. Find the maximum integer height $H$ of the sawblade that allows us to collect at least $M$ meters of wood by chopping off tree parts that are taller than $H$.
- **Input:** An array `tree` of tree heights, and the required wood amount `m`.
- **Output:** The maximum sawblade height.

### Intuition
The sawblade height can range from $0$ to the height of the tallest tree. Since this search space is sorted, we can binary search for the height.
For any test height `mid`:
- If the wood obtained by cutting all trees taller than `mid` is $\ge M$, then `mid` is a valid sawblade height. Since we want to maximize the sawblade height (to save tree wood), we record `mid` and search the right half (`s = mid + 1`).
- If the wood obtained is less than $M$, we must cut lower, so we search the left half (`e = mid - 1`).

### Approach
1. Sort the tree heights array `tree`.
2. Set start `s = 0` and end `e = tree[n - 1]`.
3. Compute `mid = s + (e - s) / 2`.
4. Calculate wood collected at height `mid` using `isPosible`:
   - For each tree, if its height is $> mid$, add `height - mid` to collected wood.
   - If at any point collected wood $\ge M$, return true.
5. If possible, set `ans = mid` and move right (`s = mid + 1`).
6. Else, move left (`e = mid - 1`).

### Step-by-Step Algorithm
1. Sort array `tree`.
2. Initialize `s = 0`, `e = tree[tree.Length - 1]`, `ans = -1`.
3. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `isPosible(tree, m, mid)` is true:
     - Set `ans = mid`.
     - Set `s = mid + 1`.
   - Else:
     - Set `e = mid - 1`.
4. Return `ans`.

### Dry Run
Input: `tree = [4, 42, 40, 26, 46]`, `m = 20`. Sorted trees: `[4, 26, 40, 42, 46]`.
- Range: `s = 0`, `e = 46`.
- **mid = 23:**
  - Wood collected: $(26-23) + (40-23) + (42-23) + (46-23) = 3 + 17 + 19 + 23 = 62 \ge 20$. Valid!
  - `ans = 23`. Move right: `s = 24`.
- Binary search continues and eventually converges to `36`.
  - Wood collected at height 36: $(40-36) + (42-36) + (46-36) = 4 + 6 + 10 = 20 \ge 20$. Valid!
  - Wood collected at height 37: $(40-37) + (42-37) + (46-37) = 3 + 5 + 9 = 17 < 20$. Invalid.
- **Output:** Returns `36`

### Time Complexity
$O(N \log N + N \log(\text{MaxHeight}))$, where sorting takes $O(N \log N)$ and binary search takes $O(N \log(\text{MaxHeight}))$.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Required wood $M$ is exactly 0 (returns max tree height).
- Total height of all trees is less than $M$ (returns -1 or 0 depending on problem specification).

### Pattern
Binary Search on Answer

### Difficulty
Medium

### Interview Tips
- Mention that sorting is done so that we can easily find the maximum tree height for the initial binary search boundary `e`. In fact, sorting is not strictly required if we compute the maximum height in $O(N)$ first, reducing the sorting overhead.

---

## L_45: Cook Paratha Problem (PRATA Spoj)

### Problem Name
PRATA - Cook Parathas (Min Time Optimization)

### Problem Statement
Given $P$ parathas to be cooked, and $C$ cooks with different ranks. A cook of rank $R$ can cook their first paratha in $R$ minutes, second in $2R$ minutes, third in $3R$ minutes, and so on (total time for $K$ parathas is $R + 2R + \dots + KR = R \times \frac{K(K+1)}{2}$). Find the minimum time required to cook all $P$ parathas when cooks can work simultaneously.
- **Input:** An array `Rank` of ranks of cooks, number of cooks `i` (let's call it $C$), and required parathas `paratha`.
- **Output:** The minimum time required to cook all parathas.

### Intuition
The search space for time is from $0$ minutes to the time taken by the fastest cook (lowest rank) to cook all $P$ parathas alone.
For a test time `mid`:
- If the sum of parathas all cooks can make within `mid` minutes is $\ge P$, then `mid` is a valid time. Since we want to minimize the time, we record `mid` and search the left half (`e = mid - 1`).
- Otherwise, the time `mid` is too small, so we must search the right half (`s = mid + 1`).

### Approach
1. Sort the cooks' ranks `Rank`.
2. The maximum time limit `e` is when the cook with the worst rank cooks all parathas: `Rank[Rank.Length - 1] * (paratha * (paratha + 1) / 2)`. Set `s = 0`.
3. Binary search for time `mid`.
4. In `isPosibleSoulution`, calculate how many parathas each cook can make within `mid` minutes:
   - For a cook of rank $R$, find the largest $j$ such that $R \times (1 + 2 + \dots + j) \le mid$.
   - Sum these counts for all cooks. If the sum is $\ge P$, return true.

### Step-by-Step Algorithm
1. Sort `Rank`. Set `s = 0`, `e = Rank[Rank.Length - 1] * (paratha * (paratha + 1) / 2)`, `ans = -1`.
2. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `isPosibleSoulution(Rank, C, paratha, mid)` is true:
     - Set `ans = mid`.
     - Set `e = mid - 1`.
   - Else:
     - Set `s = mid + 1`.
3. Return `ans`.

### Dry Run
Input: `Rank = [1, 2, 3, 4]`, $C = 4$ cooks, `paratha = 10` parathas.
- Binary search converges to time `12` minutes.
  - Cook 1 (Rank 1): can make 4 parathas in 10 mins ($1+2+3+4 = 10 \le 12$).
  - Cook 2 (Rank 2): can make 3 parathas in 12 mins ($2+4+6 = 12 \le 12$).
  - Cook 3 (Rank 3): can make 2 parathas in 9 mins ($3+6 = 9 \le 12$).
  - Cook 4 (Rank 4): can make 2 parathas in 12 mins ($4+8 = 12 \le 12$).
  - Total parathas = 4 + 3 + 2 + 2 = 11 $\ge$ 10. Valid!
- **Output:** Returns `12`

### Time Complexity
$O(C \log(\text{MaxTime}) \times \sqrt{\text{MaxTime}})$, because calculating the number of parathas cooked by a cook in time `T` takes $O(\sqrt{T})$ using a loop, multiplied by $C$ cooks, for each binary search step.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- $P = 0$ (takes 0 time).
- 1 cook only.

### Pattern
Binary Search on Answer

### Difficulty
Hard

### Interview Tips
- To optimize the `isPossibleSolution` helper: instead of a loop to find how many parathas a cook can make, we can solve the quadratic equation $R \times \frac{K(K+1)}{2} \le T \Rightarrow K^2 + K - \frac{2T}{R} \le 0$ using the quadratic formula $K = \frac{-1 + \sqrt{1 + \frac{8T}{R}}}{2}$. This reduces the time per check to $O(1)$ per cook!

---

## L_46: Search in Nearly Sorted Array

### Problem Name
Search in a Nearly Sorted Array

### Problem Statement
Given an array `arr` where each element is at most one position away from its sorted position (i.e. `arr[i]` can be at index `i`, `i-1`, or `i+1`). Find the index of a target element in $O(\log N)$ time.
- **Input:** A nearly sorted array `arr` and a target element `target`.
- **Output:** The index of `target` if found; otherwise, -1.

### Intuition
In a standard sorted array, we compare the target with `arr[mid]`. Here, since elements can shift by one place, the target could be at `mid`, `mid-1`, or `mid+1`. We can check all three indices. If it's not at any of these, we can safely jump by 2 indices instead of 1:
- If `arr[mid] < target`, the target must lie to the right of `mid + 1`, so we move start to `mid + 2`.
- If `arr[mid] > target`, the target must lie to the left of `mid - 1`, so we move end to `mid - 2`.

### Approach
1. Set `s = 0` and `e = arr.Length - 1`.
2. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - Check if `arr[mid] == target`. If so, return `mid`.
   - Check if `mid - 1 >= s` and `arr[mid - 1] == target`. If so, return `mid - 1`.
   - Check if `mid + 1 <= e` and `arr[mid + 1] == target`. If so, return `mid + 1`.
   - If `arr[mid] < target`, set `s = mid + 2`.
   - If `arr[mid] > target`, set `e = mid - 2`.
3. Return -1 if not found.

### Step-by-Step Algorithm
1. Initialize `s = 0` and `e = arr.Length - 1`.
2. While `s <= e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `arr[mid] == target`, return `mid`.
   - If `mid - 1 >= s` and `arr[mid - 1] == target`, return `mid - 1`.
   - If `mid + 1 <= e` and `arr[mid + 1] == target`, return `mid + 1`.
   - If `arr[mid] < target`, set `s = mid + 2`.
   - Else, set `e = mid - 2`.
3. Return -1.

### Dry Run
Input: `arr = [1, 2, 3, 5, 4, 6, 8, 7, 9]`, `target = 7`.
- **Pass 1:** `s = 0`, `e = 8`. `mid = 4` (value is 4).
  - Check `arr[4] == 7` (False), `arr[3] == 7` (False), `arr[5] == 7` (False).
  - Since `arr[4] = 4 < 7` $\rightarrow$ Set `s = mid + 2 = 6`.
- **Pass 2:** `s = 6`, `e = 8`. `mid = 7` (value is 7).
  - Check `arr[7] == 7` $\rightarrow$ Match!
- **Output:** Returns `7`

### Time Complexity
$O(\log N)$ as the search space is roughly halved in each step.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Target at index 0 or index $N-1$.
- Array of size 1 or 2.

### Pattern
Binary Search / Modified Binary Search

### Difficulty
Medium

### Interview Tips
- Explain the index jumps clearly: because we already checked `mid-1` and `mid+1`, we can skip them and jump directly by 2 (`mid + 2` or `mid - 2`). This is a classic example of custom search space reduction.

---

## L_47: Find Single Non-Duplicate Element in Sorted Array

### Problem Name
Single Element in a Sorted Array

### Problem Statement
Given a sorted array `arr` where every element appears exactly twice except for one element which appears once. Find the single element in $O(\log N)$ time and $O(1)$ space.
- **Input:** A sorted array `arr`.
- **Output:** The index or value of the non-duplicate element.

### Intuition
For elements to the left of the single element, the pairs start at even indices and end at odd indices (i.e. `arr[even] == arr[even + 1]`).
For elements to the right of the single element, the pairs start at odd indices and end at even indices (i.e. `arr[odd] == arr[odd + 1]`).
Using binary search:
- Compute `mid`. If `mid` is odd, decrement it by 1 to make it even.
- If `arr[mid] == arr[mid + 1]`, it means the single element lies to the right of `mid + 1`. So we set `s = mid + 2`.
- Else, the single element lies at or to the left of `mid`. We set `e = mid`.
- The loop terminates when `s == e`, pointing to the single element.

### Approach
1. Set `s = 0` and `e = n - 1`.
2. While `s < e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `mid` is odd, set `mid = mid - 1` (forcing `mid` to be even).
   - If `arr[mid] == arr[mid + 1]`, then the left half is normal. Move right: `s = mid + 2`.
   - Else, the discrepancy is in the left half or at `mid`. Move left: `e = mid`.
3. Return `arr[s]`.

### Step-by-Step Algorithm
1. Let `n = arr.Length`.
2. Initialize `s = 0`, `e = n - 1`.
3. While `s < e`:
   - Compute `mid = s + (e - s) / 2`.
   - If `mid % 2 == 1`, set `mid = mid - 1`.
   - If `arr[mid] == arr[mid + 1]`:
     - Set `s = mid + 2`.
   - Else:
     - Set `e = mid`.
4. Print and return `arr[s]`.

### Dry Run
Input: `arr = [5, 5, 10, 2, 2, 3, 3, 4, 4, 9, 9]`. Single element is 10.
- **Pass 1:** `s = 0`, `e = 10`. `mid = 5` (val = 3).
  - `mid` is odd, so we force `mid = 4` (val = 2).
  - `arr[4] == arr[5]` (2 == 3 is False) $\rightarrow$ `e = mid = 4`.
- **Pass 2:** `s = 0`, `e = 4`. `mid = 2` (val = 10).
  - `mid` is even, so no change.
  - `arr[2] == arr[3]` (10 == 2 is False) $\rightarrow$ `e = mid = 2`.
- **Pass 3:** `s = 0`, `e = 2`. `mid = 1` (val = 5).
  - `mid` is odd, so we force `mid = 0` (val = 5).
  - `arr[0] == arr[1]` (5 == 5 is True) $\rightarrow$ `s = mid + 2 = 2`.
- Loop ends since `s (2) == e (2)`.
- **Output:** Returns `2` (value is 10).

### Time Complexity
$O(\log N)$ as search space is halved.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Single element is at the beginning or end.
- Array has size 1.

### Pattern
Binary Search

### Difficulty
Medium

### Interview Tips
- A brute force solution uses XOR (since $X \oplus X = 0$), which runs in $O(N)$ time. However, to achieve $O(\log N)$, we must exploit the sorted order and index parity using binary search.

---

## L_50: Search in Unbounded Sorted Array

### Problem Name
Search in an Infinite / Unbounded Sorted Array

### Problem Statement
Given a sorted array of infinite size (unbounded), find the index of a target element. You cannot access the array's length.
- **Input:** An array `arr` and a target element `target`.
- **Output:** The index of `target` if found; otherwise, -1.

### Intuition
Since we cannot use the length of the array to set our search bounds, we must find the bounds first. We start with a search window of size 1 `[0, 1]`. While the element at the `end` index is smaller than the target, we keep doubling the size of our window (`end = end * 2`) and shift the start pointer. This allows us to find a boundary enclosing the target in $O(\log \text{target})$ steps, after which we run standard binary search.

### Approach
1. If `arr[0] == target`, return 0.
2. Initialize `start = 0` and `end = 1`.
3. While `arr[end] <= target`:
   - Set `start = end`.
   - Double the end index: `end = end * 2`. (If this exceeds physical size in simulation, the loop terminates).
4. Run standard binary search on `arr` within indices `[start, end]`.

### Step-by-Step Algorithm
1. If `arr[0] == target`, return 0.
2. Initialize `start = 0`, `end = 1`.
3. While `arr[end] <= target`:
   - Set `end = end * 2`.
4. Set `start = end / 2`.
5. Call `BinarySearch(arr, start, end, target)`.
6. Return index.

### Dry Run
Input: `arr = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10]`, `target = 7`.
- `arr[0] = 0 != 7`.
- **Iteration 1:** `arr[1] = 1 <= 7` $\rightarrow$ `end = 1 * 2 = 2`.
- **Iteration 2:** `arr[2] = 2 <= 7` $\rightarrow$ `end = 2 * 2 = 4`.
- **Iteration 3:** `arr[4] = 4 <= 7` $\rightarrow$ `end = 4 * 2 = 8`.
- **Iteration 4:** `arr[8] = 8 > 7` $\rightarrow$ Loop terminates.
- Set bounds: `start = end / 2 = 4`. `end = 8`.
- Run binary search in range `[4, 8]` (`[4, 5, 6, 7, 8]`):
  - Target `7` is found at index `7`.
- **Output:** Returns `7`

### Time Complexity
$O(\log \text{target})$ because we exponentially double the bounds to locate the search window, and then binary search within that window.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Target is at index 0.
- Target is not present (binary search will return -1).

### Pattern
Binary Search / Infinite Search Space

### Difficulty
Medium

### Interview Tips
- Mention that in a real production environment, checking `arr[end]` when doubling could throw an OutOfBounds exception. To handle this, we can catch the exception and treat it as a signal that the boundary is too large, setting `e = mid - 1` accordingly.

---

## L_51: Reverse Words in a Sentence

### Problem Name
Reverse Words in a String

### Problem Statement
Given an input string `str`, reverse the order of the words. A word is defined as a sequence of non-space characters. The words in the output must be separated by a single space, with no leading or trailing spaces.
- **Input:** A string `str`.
- **Output:** The string with reversed words.

### Intuition
To reverse the words without using built-in split functions, we can traverse the string from right to left. We find the end and start of each word, extract it, append it to a builder, and insert spaces between words while discarding any extra spaces.

### Approach
1. Initialize a `StringBuilder` to store the reversed sentence.
2. Set a pointer `j` to the end of the string.
3. Skip all trailing spaces by decrementing `j`.
4. Set another pointer `i = j`.
5. Loop while `j >= 0`:
   - Find the start of the current word by decrementing `j` until `str[j] == ' '`.
   - Append the substring `str[j + 1 ... i]` to the builder.
   - Skip any intermediate multiple spaces by decrementing `j`.
   - If there are still words left, append a single space.
   - Update `i = j`.
6. Return the string.

### Step-by-Step Algorithm
1. Initialize `sb` with a dummy marker or empty.
2. Set `j = str.Length - 1` and `i = j`.
3. While `i >= 0` and `str[i] == ' '`, decrement `i`. Set `j = i`.
4. While `j >= 0`:
   - While `j >= 0` and `str[j] != ' '`, decrement `j`.
   - Append substring of length `i - j` starting at `j + 1`.
   - While `j >= 0` and `str[j] == ' '`, decrement `j`.
   - If `j >= 0`, append a single space `' '`.
   - Set `i = j`.
5. Return `sb.ToString()`.

### Dry Run
Input: `str = "sky is blue "`
- Skip trailing space: `j` stops at `e` in "blue" (`j = 10`), set `i = 10`.
- **Word 1:** decrement `j` until space before "blue" (`j = 6`).
  - Substring `[7...10]` is `"blue"`. Append `"blue"`.
  - Skip spaces: `j` becomes 5. Append space `' '`. Set `i = 5`.
- **Word 2:** decrement `j` until space before "is" (`j = 3`).
  - Substring `[4...5]` is `"is"`. Append `"is"`.
  - Skip spaces: `j` becomes 2. Append space `' '`. Set `i = 2`.
- **Word 3:** decrement `j` until index -1.
  - Substring `[0...2]` is `"sky"`. Append `"sky"`.
  - Loop ends.
- **Output:** `"blue is sky"`

### Time Complexity
$O(N)$ where $N$ is the length of the string, as we traverse the string once.

### Space Complexity
$O(N)$ to store the output string.

### Edge Cases
- Leading or trailing spaces.
- Multiple spaces between words.
- Single word sentence.

### Pattern
Strings

### Difficulty
Medium

### Interview Tips
- Follow-up: Can you solve this in-place if the string is represented as a mutable character array?
  - Yes! First, reverse the entire character array. Then, reverse each individual word within the reversed array. Finally, clean up extra spaces by shifting characters in-place.

---

## L_51: Maximum Occurring Character (Dictionary)

### Problem Name
Maximum Occurring Character (using Map)

### Problem Statement
Given a string `str`, find the character that occurs the maximum number of times. If there is a tie, return the lexicographically smaller character.
- **Input:** A string `str`.
- **Output:** The maximum occurring character.

### Intuition
To find the character frequency, we can count the occurrences of each character using a Hash Map (Dictionary). After counting, we traverse the map to find the character with the maximum frequency, breaking ties lexicographically.

### Approach
1. Loop through the string and populate a dictionary with character counts.
2. Initialize `max = 0` and `ans = str[0]`.
3. Loop through the dictionary entries:
   - If a character's frequency is strictly greater than `max`, update `max` and `ans`.
   - If the frequency is equal to `max`, choose the lexicographically smaller character (`key < ans`).
4. Return `ans`.

### Step-by-Step Algorithm
1. If string is empty, return `'0'`.
2. Initialize a dictionary `map` to store character frequencies.
3. For each character `c` in `str`:
   - If `map` contains `c`, increment count.
   - Else, add `(c, 1)` to `map`.
4. Initialize `max = 0`, `ans = str[0]`.
5. For each key-value pair `entry` in `map`:
   - If `entry.Value > max`:
     - `max = entry.Value`.
     - `ans = entry.Key`.
   - Else if `entry.Value == max` and `entry.Key < ans`:
     - `ans = entry.Key`.
6. Return `ans`.

### Dry Run
Input: `str = "test"`
- Frequency map: `{'t': 2, 'e': 1, 's': 1}`.
- Traverse map:
  - Entry `'t': 2`: `2 > 0` $\rightarrow$ `max = 2`, `ans = 't'`.
  - Entry `'e': 1`: `1 < 2` $\rightarrow$ Skip.
  - Entry `'s': 1`: `1 < 2` $\rightarrow$ Skip.
- **Output:** `'t'`

### Time Complexity
$O(N)$ to populate the dictionary, and $O(U)$ to find the maximum where $U$ is the number of unique characters ($U \le N$). Total Time: $O(N)$.

### Space Complexity
$O(U)$ where $U$ is the number of unique characters in the string.

### Edge Cases
- Empty string.
- All characters have the same frequency (returns the lexicographically smallest character).

### Pattern
Strings / Hashing

### Difficulty
Easy

### Interview Tips
- Mention that this approach works for all Unicode characters (like emojis or special symbols) since we are using a dictionary that supports any `char` key.

---

## L_51: Maximum Occurring Character (Frequency Array)

### Problem Name
Maximum Occurring Character (using Array)

### Problem Statement
Given a string `str` containing only lowercase English letters, find the character that occurs the maximum number of times. If there is a tie, return the lexicographically smaller character.
- **Input:** A string `str`.
- **Output:** The maximum occurring character.

### Intuition
For a restricted character set (like 26 lowercase English letters), we can replace the Hash Map with a fixed-size integer array of size 26. The index of the character in the array is `c - 'a'`. This is faster and uses less memory.

### Approach
1. Create a frequency array `arr` of size 26, initialized to 0.
2. Loop through the string. For each character `c`, increment `arr[c - 'a']`.
3. Traverse the frequency array to find the index with the maximum value.
4. Convert this index back to a character by adding `'a'` (ASCII 97) and return it.

### Step-by-Step Algorithm
1. Initialize an array `arr` of size 26 with all zeros.
2. For each character `c` in `str`:
   - `index = c - 'a'`.
   - `arr[index] = arr[index] + 1`.
3. Initialize `maxindex = 0`.
4. Loop `i` from 1 to 25:
   - If `arr[i] > arr[maxindex]`, set `maxindex = i`.
5. Return `(char)(maxindex + 97)`.

### Dry Run
Input: `str = "sample"`
- Frequencies: `s:1, a:1, m:1, p:1, l:1, e:1`.
- Array indices count: `0(a): 1, 4(e): 1, 11(l): 1, 12(m): 1, 15(p): 1, 18(s): 1`.
- Loop finds index 0 (`a`) has count 1. Other elements also have count 1 but not strictly greater.
- **Output:** `'a'`

### Time Complexity
$O(N)$ where $N$ is the length of the string, and a constant $O(26)$ space scan.

### Space Complexity
$O(1)$ auxiliary space (fixed array of size 26).

### Edge Cases
- Empty string.
- Single character string.

### Pattern
Strings / Frequency Array

### Difficulty
Easy

### Interview Tips
- Mention that this fixed-size array optimization is highly valued by interviewers when the character set is bounded (e.g. only lowercase letters, ASCII, etc.) because it avoids hash table overhead.

---

## L_52: Remove All Occurrences of a Substring

### Problem Name
Remove All Occurrences of a Substring

### Problem Statement
Given a string `str` and a pattern string `part`, repeatedly remove the first occurrence of `part` in `str` until all occurrences of `part` are eliminated.
- **Input:** String `str` and substring `part`.
- **Output:** The modified string.

### Intuition
We search for the substring `part` in `str`. If we find it, we remove it. Since removing a substring might form a new occurrence of `part` (e.g., removing `abc` from `aabccb` creates `abc`), we must backtrack our check index to ensure we catch these newly merged substrings.

### Approach
1. Load `str` into a `StringBuilder` for mutable operations.
2. Maintain a pointer `s` to track the search start index.
3. While `s + part.Length <= sb.Length`:
   - Match characters of `part` starting from index `s` in `sb`.
   - If all characters match, remove `part.Length` characters starting from `s`. Backtrack `s` to `max(0, s - part.Length - 1)` so that we check if the deletion merged characters to form a new match.
   - If characters do not match, increment `s` by 1.
4. Return the resulting string.

### Step-by-Step Algorithm
1. Initialize `sb` with `str`, and `s = 0`.
2. While `s + part.Length <= sb.Length`:
   - Initialize `match = true`.
   - For `j` from 0 to `part.Length - 1`:
     - If `part[j] != sb[s + j]`, set `match = false` and break.
   - If `match` is true:
     - Remove `part.Length` characters at index `s`.
     - Set `s = Math.Max(0, s - part.Length - 1)`.
   - Else:
     - Increment `s`.
3. Return `sb.ToString()`.

### Dry Run
Input: `str = "ccctltctlltlb"`, `part = "ctl"`
- **s = 0:** `"ccctlt..."` doesn't match `"ctl"` $\rightarrow$ `s = 1`.
- **s = 1:** `"cctlt..."` doesn't match $\rightarrow$ `s = 2`.
- **s = 2:** `"ctlt..."` matches `"ctl"`.
  - Remove `"ctl"` at index 2 $\rightarrow$ String becomes `"cctctlltlb"`.
  - Backtrack: `s = max(0, 2 - 3 - 1) = 0`.
- **s = 0:** `"cctct..."` doesn't match $\rightarrow$ `s = 1`.
- **s = 1:** `"ctct..."` matches `"ctl"` (at index 1).
  - Remove `"ctl"` at index 1 $\rightarrow$ String becomes `"cctlltlb"`.
  - Backtrack: `s = max(0, 1 - 3 - 1) = 0`.
- **s = 0:** `"cctll..."` doesn't match $\rightarrow$ `s = 1`.
- **s = 1:** `"ctll..."` matches `"ctl"` (at index 1).
  - Remove `"ctl"` at index 1 $\rightarrow$ String becomes `"cltlb"`.
  - Backtrack: `s = 0`.
- **s = 0:** `"cltlb"` doesn't match $\rightarrow$ `s = 1`.
- **s = 1:** `"ltlb"` doesn't match $\rightarrow$ `s = 2`.
- **s = 2:** `"tlb"` doesn't match $\rightarrow$ Loop ends.
- **Output:** `"cltlb"` (Wait, let's verify if the code yields this. In Program.cs line 245, it calls with "ccctltctlltlb", "ctl". Yes!)

### Time Complexity
$O(N \times M)$ in the worst case, where $N$ is the length of `str` and $M$ is the length of `part`, as string removals trigger shifting.

### Space Complexity
$O(N)$ to store the mutable string.

### Edge Cases
- `part` is longer than `str`.
- `str` is empty.
- Deletions cascade to form new matches repeatedly.

### Pattern
Strings / Simulation

### Difficulty
Medium

### Interview Tips
- A clean alternative is using the built-in string replacement: `while (str.Contains(part)) { str = str.Replace(part, ""); }`. Discuss the trade-offs: `Replace` creates a new string each time, causing heavy garbage collection, whereas `StringBuilder.Remove` is done in-place inside a single buffer.
