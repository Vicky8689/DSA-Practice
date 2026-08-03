## MyLinkedList: Add Node at Start

### Problem Name
Insert at Head of Linked List

### Problem Statement
Given a singly linked list and an integer `data`, insert a new node with this data at the beginning of the list.
- **Input:** Integer `data`.
- **Output:** Modifies the list by adding the new node at the start and updating the Head pointer.

### Intuition
To insert a node at the start, the new node's `next` pointer must point to the current `Head` node of the list. Then, the list's `Head` reference is updated to point to this new node.

### Approach
1. Create a new node `temp` with the given `data`.
2. Set `temp.next = Head`.
3. Update `Head = temp`.

### Step-by-Step Algorithm
1. Create new node: `Node temp = new Node { data = data, next = Head }`.
2. Set `Head = temp`.

### Dry Run
Input: List = `2 -> 4 -> Null`, `data = 1`.
- Create new node `temp` with data `1` and `next` pointing to `2` (the current head).
- Set `Head = temp`.
- **Output:** List becomes `1 -> 2 -> 4 -> Null`

### Time Complexity
$O(1)$ since the insertion requires a constant number of pointer updates regardless of list length.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- List is empty (head is null). The new node will have `next = null` and become the sole head node.

### Pattern
Linked List

### Difficulty
Easy

### Interview Tips
- Inserting at the head of a singly linked list is always a constant time $O(1)$ operation, which is much faster than inserting at the beginning of an array ($O(N)$ due to shifting elements).

---

## MyLinkedList: Add Node at End

### Problem Name
Insert at Tail of Linked List

### Problem Statement
Given a singly linked list and an integer `data`, insert a new node with this data at the end of the list.
- **Input:** Integer `data`.
- **Output:** Modifies the list by appending the node and updating the Last (Tail) pointer.

### Intuition
If we maintain a reference to the last node (`Last`), we can insert at the end in $O(1)$ time by pointing the current tail node's `next` pointer to the new node, and then updating the tail reference to point to this new node.

### Approach
1. Create a new node with `data` and `next = null`.
2. Set `Last.next = new Node`.
3. Update `Last = Last.next`.

### Step-by-Step Algorithm
1. Create new node: `Node newNode = new Node { data = data, next = null }`.
2. Set `Last.next = newNode`.
3. Set `Last = newNode`.

### Dry Run
Input: List = `1 -> 2 -> Null` (where `Last` points to node 2), `data = 4`.
- Create new node with data `4` and `next = null`.
- Set `Last.next` (node 2's next) = node 4.
- Update `Last` to point to node 4.
- **Output:** List becomes `1 -> 2 -> 4 -> Null`

### Time Complexity
$O(1)$ because we maintain a `Last` pointer. (Without a tail pointer, we would have to traverse the entire list, taking $O(N)$ time).

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- List is empty (Head is null). In this case, both Head and Last are set to the new node.

### Pattern
Linked List

### Difficulty
Easy

### Interview Tips
- Maintaining a tail pointer is a standard optimization in linked list designs to make append operations $O(1)$.

---

## MyLinkedList: Insert Node at specific Position

### Problem Name
Insert at Index in Linked List

### Problem Statement
Insert a new node with a given `data` at a specified position `val` in the linked list.
- **Input:** Integer position `val` (1-indexed) and integer `data`.
- **Output:** Modifies the list by inserting the new node at the specified position.

### Intuition
To insert a node at position $P$, we need to locate the node at position $P - 1$. Once found, we link the new node to the node currently at position $P$ (`temp.next`), and then link the node at $P - 1$ to the new node.

### Approach
1. Set a pointer `temp` to `Head` and initialize `count = 1`.
2. Traverse the list until `count < val - 1` to reach the node just before the insertion position.
3. Create the new node: `newNode`.
4. Link `newNode.next = temp.next`.
5. Link `temp.next = newNode`.

### Step-by-Step Algorithm
1. Initialize `count = 1` and `temp = Head`.
2. While `count < val - 1`:
   - Set `temp = temp.next`.
   - Increment `count`.
3. Create new node: `Node newNode = new Node { data = data, next = temp.next }`.
4. Set `temp.next = newNode`.

### Dry Run
Input: List = `1 -> 2 -> 4 -> Null`, insert `data = 3` at `val = 3`.
- `count = 1`, `temp = Head` (node 1).
- Loop condition: `count < 3 - 1` (1 < 2 is True):
  - `temp = temp.next` (node 2).
  - `count = 2`.
- Loop condition: `2 < 2` is False $\rightarrow$ Loop terminates. `temp` is node 2.
- Create new node with data `3` and `next` pointing to `temp.next` (node 4).
- Set `temp.next` (node 2's next) = new node 3.
- **Output:** List becomes `1 -> 2 -> 3 -> 4 -> Null`

### Time Complexity
$O(P)$ where $P$ is the insertion position. In the worst case (inserting near the end), we traverse $O(N)$ nodes.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Inserting at the beginning (`val = 1`) should be handled separately as it updates the head.
- Position is out of bounds (greater than list length).

### Pattern
Linked List

### Difficulty
Easy

### Interview Tips
- Be careful with null pointer exceptions. When traversing, always ensure `temp != null` and `temp.next != null` to avoid crashing if the target index is out of bounds.

---

## MyLinkedList: Reverse Linked List (Iterative)

### Problem Name
Reverse a Singly Linked List (Iterative)

### Problem Statement
Reverse a singly linked list in-place using iteration.
- **Input:** Head of the singly linked list.
- **Output:** Modifies the list to reverse the link directions, returning the new Head.

### Intuition
To reverse the list, we must change the `next` pointer of each node to point to its predecessor instead of its successor. Since we will lose the reference to the next node once we update its link, we must store the next node in a temporary pointer before making the swap. We use three pointers: `P` (previous), `c` (current), and `f` (forward/next).

### Approach
1. Initialize `c = Head`, `P = null`, and `Last = Head`.
2. Loop while `c != null`:
   - Store the next node: `f = c.next`.
   - Reverse current node's link: `c.next = P`.
   - Shift pointers: `P = c`, `c = f`.
3. Set `Head = P` to establish the new starting node.

### Step-by-Step Algorithm
1. If `Head is null` or `Head.next is null`, return.
2. Initialize `c = Head`, `P = null`, and `Last = Head`.
3. While `c != null`:
   - Set `f = c.next`.
   - Set `c.next = P`.
   - Set `P = c`.
   - Set `c = f`.
4. Set `Head = P`.

### Dry Run
Input: List = `1 -> 2 -> 3 -> Null`
- Initialize: `c = 1`, `P = null`, `Last = 1`.
- **Iteration 1:**
  - `f = c.next` (node 2).
  - `c.next = P` (node 1 points to null).
  - `P = c` (node 1).
  - `c = f` (node 2).
- **Iteration 2:**
  - `f = c.next` (node 3).
  - `c.next = P` (node 2 points to node 1).
  - `P = c` (node 2).
  - `c = f` (node 3).
- **Iteration 3:**
  - `f = c.next` (null).
  - `c.next = P` (node 3 points to node 2).
  - `P = c` (node 3).
  - `c = f` (null).
- Loop terminates since `c == null`.
- Set `Head = P` (node 3).
- **Output:** List becomes `3 -> 2 -> 1 -> Null`

### Time Complexity
$O(N)$ where $N$ is the number of nodes in the linked list, as we traverse the list exactly once.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- Empty list.
- Single node list.

### Pattern
Linked List / Two Pointer (Three Pointer)

### Difficulty
Easy

### Interview Tips
- Reversing a linked list is the most fundamental linked list problem. You must be able to write the iterative version flawlessly on a whiteboard without syntax errors.

---

## MyLinkedList: Reverse Linked List (Recursive)

### Problem Name
Reverse a Singly Linked List (Recursive)

### Problem Statement
Reverse a singly linked list in-place using recursion.
- **Input:** Head of the singly linked list.
- **Output:** Modifies the list to reverse the link directions, establishing the new Head.

### Intuition
The recursive strategy is to split the list into the head node and the remaining sublist. We recursively reverse the sublist. Once the sublist is reversed, the head node's successor (which is now the tail of the reversed sublist) must point back to the head node, and the head node's `next` must point to `null`.

### Approach
1. Start recursion with `c = Head` and `P = null`.
2. In `ReverseSolve(p, c)`:
   - If `c == null` (base case), set the new `Head = p` and return.
   - Store the next node: `f = c.next`.
   - Reverse the current link: `c.next = p`.
   - Recurse on remaining: `ReverseSolve(c, f)`.

### Step-by-Step Algorithm
1. If `Head is null` or `Head.next is null`, return.
2. Set `c = Head`, `P = null`, and `Last = Head`.
3. Call `ReverseSolve(P, c)`.
4. Inside `ReverseSolve(p, c)`:
   - If `c == null`:
     - Set `Head = p`.
     - Return.
   - Set `f = c.next`.
   - Set `c.next = p`.
   - Call `ReverseSolve(c, f)`.

### Dry Run
Input: List = `1 -> 2 -> 3 -> Null`
- `ReverseSolve(null, 1)`:
  - `f = 2`.
  - `1.next = null`.
  - Call `ReverseSolve(1, 2)`.
- `ReverseSolve(1, 2)`:
  - `f = 3`.
  - `2.next = 1`.
  - Call `ReverseSolve(2, 3)`.
- `ReverseSolve(2, 3)`:
  - `f = null`.
  - `3.next = 2`.
  - Call `ReverseSolve(3, null)`.
- `ReverseSolve(3, null)`:
  - Base case reached: `c == null`.
  - Set `Head = 3`. Returns.
- **Output:** List becomes `3 -> 2 -> 1 -> Null`

### Time Complexity
$O(N)$ where $N$ is the number of nodes.

### Space Complexity
$O(N)$ stack space due to recursion call stack.

### Edge Cases
- Single node list.
- Empty list.

### Pattern
Linked List / Recursion

### Difficulty
Medium

### Interview Tips
- Mention that although the recursive approach is elegant, it consumes $O(N)$ stack memory, making it less optimal than the iterative $O(1)$ space version for production code with large lists.

---

## MyLinkedList: Find Middle of Linked List (Two Pointers)

### Problem Name
Middle of the Linked List (Fast & Slow Pointer)

### Problem Statement
Find the middle node of a singly linked list. If there are two middle nodes (even length list), return the second middle node.
- **Input:** Head of the singly linked list.
- **Output:** The middle `Node`.

### Intuition
We can solve this in a single pass using Floyd's Tortoise and Hare algorithm. We initialize two pointers: `slow` and `fast` at the `Head`. The `fast` pointer moves twice as fast as the `slow` pointer (i.e. `fast = fast.next.next` and `slow = slow.next`). By the time the `fast` pointer reaches the end of the list, the `slow` pointer will have reached the exact middle of the list.

### Approach
1. Initialize `fast = Head` and `slow = Head`.
2. While `fast` is not null and `fast.next` is not null:
   - Move `fast` by two steps: `fast = fast.next.next`.
   - Move `slow` by one step: `slow = slow.next`.
3. Return `slow`.

### Step-by-Step Algorithm
1. If `Head is null`, return null.
2. If `Head.next is null`, return `Head`.
3. Initialize `fast = Head` and `slow = Head`.
4. While `fast != null` and `fast.next != null`:
   - Set `fast = fast.next.next`.
   - Set `slow = slow.next`.
5. Return `slow`.

### Dry Run
Input: List = `1 -> 2 -> 3 -> 4 -> 5 -> Null` (Odd length)
- Initialize: `fast = 1`, `slow = 1`.
- **Pass 1:** `fast.next` is not null. Move: `fast = 3`, `slow = 2`.
- **Pass 2:** `fast.next` is not null. Move: `fast = 5`, `slow = 3`.
- Loop ends because `fast.next` is null.
- Returns `slow` (node 3).
- **Output:** Node 3 (value 3).

Input: List = `1 -> 2 -> 3 -> 4 -> 6 -> 7 -> Null` (Even length)
- Initialize: `fast = 1`, `slow = 1`.
- **Pass 1:** `fast = 3`, `slow = 2`.
- **Pass 2:** `fast = 6`, `slow = 3`.
- **Pass 3:** `fast = Null`, `slow = 4`.
- Loop ends because `fast` is null.
- Returns `slow` (node 4).

### Time Complexity
$O(N)$ since the fast pointer visits every second node, resulting in a single traversal of the list.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- List has 1 or 2 nodes.

### Pattern
Linked List / Fast & Slow Pointers

### Difficulty
Easy

### Interview Tips
- Fast and slow pointer technique is the standard pattern for finding the middle of a list, detecting cycles (Floyd's Cycle detection), and checking if a list is a palindrome.

---

## MyLinkedList: Find Middle of Linked List (Recursive)

### Problem Name
Middle of the Linked List (Recursive Fast & Slow)

### Problem Statement
Find the middle node of a singly linked list recursively using two pointers.
- **Input:** Head of the singly linked list.
- **Output:** The middle `Node`.

### Intuition
This is the recursive equivalent of the fast-slow pointer approach. Instead of a loop, the transition from state $(fast, slow) \rightarrow (fast.next.next, slow.next)$ is performed via recursive calls. The recursion terminates when the `fast` pointer can no longer advance.

### Approach
1. Start recursive solver `GetMiddleRecusiveSolve(fast, slow)` with `fast = Head` and `slow = Head`.
2. In `GetMiddleRecusiveSolve(fast, slow)`:
   - If `fast` is null or `fast.next` is null, the middle has been found. Return `slow`.
   - Otherwise, recurse: `GetMiddleRecusiveSolve(fast.next.next, slow.next)`.

### Step-by-Step Algorithm
1. If `Head is null`, return null.
2. If `Head.next is null`, return `Head`.
3. Set `fast = Head`, `slow = Head`.
4. Call `GetMiddleRecusiveSolve(fast, slow)`.
5. Inside `GetMiddleRecusiveSolve(fast, slow)`:
   - If `fast == null` or `fast.next == null`, return `slow`.
   - Return `GetMiddleRecusiveSolve(fast.next.next, slow.next)`.

### Dry Run
Input: List = `1 -> 2 -> 3 -> 4 -> 5 -> Null`.
- `GetMiddleRecusiveSolve(1, 1)`: `fast.next` not null $\rightarrow$ Call `GetMiddleRecusiveSolve(3, 2)`.
- `GetMiddleRecusiveSolve(3, 2)`: `fast.next` not null $\rightarrow$ Call `GetMiddleRecusiveSolve(5, 3)`.
- `GetMiddleRecusiveSolve(5, 3)`: `fast.next` is null $\rightarrow$ Base case reached! Returns node 3.
- **Output:** Node 3 (value 3).

### Time Complexity
$O(N)$ where $N$ is the number of nodes.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Empty list.

### Pattern
Linked List / Recursion

### Difficulty
Medium

### Interview Tips
- While less common, recursive formulation of standard pointer problems tests your understanding of recursion state transitions.

---

## MyLinkedList: Reverse Nodes in k-Group

### Problem Name
Reverse Nodes in k-Group

### Problem Statement
Given the head of a linked list, reverse the nodes of the list $k$ at a time and return its modified head. If the number of nodes is not a multiple of $k$, left-over nodes at the end should remain as they are.
- **Input:** Head node of list, and integer `k`.
- **Output:** Head of the modified list.

### Intuition
We can reverse the first $k$ nodes iteratively. Once the first $k$ nodes are reversed, the original `head` node will become the tail of this reversed group. We can then recursively call the function for the remaining list (starting from the $(k+1)$-th node) and link the tail of the current reversed group (`head.next`) to the head of the next reversed group returned by the recursion.

### Approach
1. Set up three pointers: `prv = null`, `curr = head`, and `next = null`.
2. Count and reverse the first $k$ nodes iteratively using standard list reversal logic.
3. If there are still nodes remaining (`next != null`), recursively call `ReverseKthList` on `next` with group size `k`.
4. Link `head.next = ReverseKthList(next, k)`.
5. Return `prv` (which is the new head of the current reversed $k$-group).

### Step-by-Step Algorithm
1. If `head == null`, return null.
2. Initialize `prv = null`, `curr = head`, `next = null`, and `count = 0`.
3. While `curr != null` and `count < k`:
   - Set `next = curr.next`.
   - Set `curr.next = prv`.
   - Set `prv = curr`.
   - Set `curr = next`.
   - Increment `count`.
4. If `next != null`:
   - Set `head.next = ReverseKthList(next, k)`.
5. Return `prv`.

### Dry Run
Input: List = `1 -> 2 -> 3 -> 4 -> 5 -> Null`, `k = 2`.
- **First Call (Group 1):**
  - Reverse first 2 nodes: `1 -> 2` becomes `2 -> 1`.
  - Pointers: `prv = 2`, `curr = 3` (which is `next`).
  - Recursive call: `ReverseKthList(3, 2)`.
    - **Second Call (Group 2):**
      - Reverse next 2 nodes: `3 -> 4` becomes `4 -> 3`.
      - Pointers: `prv = 4`, `curr = 5` (which is `next`).
      - Recursive call: `ReverseKthList(5, 2)`.
        - **Third Call (Group 3):**
          - `curr = 5`. Loop reverses 5 $\rightarrow$ `prv = 5`, `curr = null`.
          - `next = null`. Returns `prv = 5`.
      - Second call links `3.next = 5`. Returns `prv = 4`.
  - First call links `1.next = 4`. Returns `prv = 2`.
- **Output:** List becomes `2 -> 1 -> 4 -> 3 -> 5 -> Null`.

### Time Complexity
$O(N)$ since every node in the list is visited and reversed at most once.

### Space Complexity
$O(N / k)$ stack space due to recursive call stack.

### Edge Cases
- `k` is larger than the list length.
- `k = 1` (no change).

### Pattern
Linked List / Recursion

### Difficulty
Hard

### Interview Tips
- This is a very common hard interview question. Focus on handling the linkages between reversed sections carefully. Explain the recursion boundary and the base case clearly.

---

## L34: String Reversal Recursive

### Problem Name
Recursive String Reversal

### Problem Statement
Reverse a string recursively by taking the first character, reversing the remaining string, and appending the first character at the end.
- **Input:** String `str`.
- **Output:** Reverted string.

### Intuition
The reverse of a string `S` of length $N$ is `reverse(S[1...N-1]) + S[0]`.
- Base case is when string length is $\le 1$, where the reverse is the string itself.

### Approach
1. **Base Case:** If `str.Length <= 1`, return `str`.
2. **Recursive Step:** Extract the substring from index 1 to the end, call the function recursively on it, and append `str[0]` at the end.

### Step-by-Step Algorithm
1. If `str.Length == 1` or `str.Length == 0`, return `str`.
2. Return `reversStringRecursive(str.Substring(1)) + str[0]`.

### Dry Run
Input: `"abc"`
- `reversStringRecursive("abc")` returns `reversStringRecursive("bc") + 'a'`.
- `reversStringRecursive("bc")` returns `reversStringRecursive("c") + 'b'`.
- `reversStringRecursive("c")` returns `"c"` (base case).
- Unwinding: `"c" + 'b' = "cb"`, then `"cb" + 'a' = "cba"`.
- **Output:** `"cba"`

### Time Complexity
$O(N^2)$ because we make $N$ recursive calls, and each call performs a substring operation that takes $O(N)$ time.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Empty string.

### Pattern
Recursion / Strings

### Difficulty
Easy

### Interview Tips
- Mention that while this is a clean demonstration of recursion, the $O(N^2)$ time due to string copying makes the two-pointer in-place swap on a character array ($O(N)$ time, $O(1)$ space) far superior.

---

## L34: Check Palindrome Recursive

### Problem Name
Recursive Palindrome Check

### Problem Statement
Determine if a given string `str` is a palindrome recursively. A palindrome reads the same backwards as forwards.
- **Input:** String `str`, and optional search boundaries `l` (left) and `r` (right).
- **Output:** True if palindrome; otherwise, false.

### Intuition
A string `S` is a palindrome if:
1. The first and last characters match: `S[l] == S[r]`.
2. The inner substring `S[l+1 ... r-1]` is also a palindrome.
- Base cases:
  - If boundaries cross (`r <= l`) or string length is $\le 1$, return true.

### Approach
1. If boundaries crossed or string is empty, return true.
2. Check if characters at `l` and `r` are different. If so, return false.
3. Otherwise, recurse on the inner bounds: `isPalindrome(str, l + 1, r - 1)`.

### Step-by-Step Algorithm
1. If `str` is null/empty or `r <= l`, return true.
2. If `str[l] != str[r]`, return false.
3. Return `isPalindrome(str, l + 1, r - 1)`.

### Dry Run
Input: `str = "abcaba"`, `l = 0`, `r = 5`.
- **l = 0, r = 5:** `str[0] = 'a' == str[5] = 'a'`. Call `(str, 1, 4)`.
- **l = 1, r = 4:** `str[1] = 'b' == str[4] = 'b'`. Call `(str, 2, 3)`.
- **l = 2, r = 3:** `str[2] = 'c' != str[3] = 'a'` $\rightarrow$ Returns `false`.
- **Output:** Returns `false`

### Time Complexity
$O(N)$ where $N$ is string length. We make at most $N/2$ calls.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Empty string.
- Odd or even length palindromes.

### Pattern
Recursion / Strings

### Difficulty
Easy

### Interview Tips
- This recursive method is standard. Explain that we pass the indices `l` and `r` instead of slicing the string to avoid $O(N)$ string copy overhead at each recursion level, keeping the time complexity strictly $O(N)$ with no extra heap allocation.

---

## L34: Power $a^b$ Recursive

### Problem Name
Binary Exponentiation (Recursive $a^b$)

### Problem Statement
Compute the value of $a$ raised to the power $b$ ($a^b$) recursively in $O(\log b)$ time.
- **Input:** Base `a` and exponent `b`.
- **Output:** Result of $a^b$.

### Intuition
We can compute $a^b$ in logarithmic time using binary exponentiation:
- If $b$ is even, $a^b = (a^{b/2})^2$.
- If $b$ is odd, $a^b = a \times (a^{b/2})^2$.
This reduces the number of multiplications from $b$ to $\log_2 b$.

### Approach
1. **Base Cases:**
   - If $b == 0$, return 1.
   - If $b == 1$, return $a$.
2. **Recursive Step:** Compute `ans = aToPoewerB(a, b / 2)`.
3. **Processing:**
   - If $b$ is even, return `ans * ans`.
   - If $b$ is odd, return `a * ans * ans`.

### Step-by-Step Algorithm
1. If `b == 0`, return 1.
2. If `b == 1`, return `a`.
3. Set `ans = aToPoewerB(a, b / 2)`.
4. If `b % 2 == 0`, return `ans * ans`.
5. Else, return `a * ans * ans`.

### Dry Run
Input: `a = 2`, `b = 9`.
- `aToPoewerB(2, 9)`: `b = 9` (odd). Computes `ans = aToPoewerB(2, 4)`. Returns `2 * ans * ans`.
- `aToPoewerB(2, 4)`: `b = 4` (even). Computes `ans = aToPoewerB(2, 2)`. Returns `ans * ans`.
- `aToPoewerB(2, 2)`: `b = 2` (even). Computes `ans = aToPoewerB(2, 1)`. Returns `ans * ans`.
- `aToPoewerB(2, 1)`: `b = 1` $\rightarrow$ Base case, returns `2`.
- Unwinding calculations:
  - For `b = 2`: returns `2 * 2 = 4`.
  - For `b = 4`: returns `4 * 4 = 16`.
  - For `b = 9`: returns `2 * 16 * 16 = 512`.
- **Output:** Returns `512`

### Time Complexity
$O(\log b)$ since $b$ is divided by 2 in each recursive call.

### Space Complexity
$O(\log b)$ stack space.

### Edge Cases
- $b = 0$.

### Pattern
Recursion / Mathematics

### Difficulty
Medium

### Interview Tips
- Binary exponentiation is a crucial algorithm for large power computations (e.g. modular exponentiation). Emphasize the logarithmic time reduction.

---

## L34: Power $a^b$ Iterative

### Problem Name
Binary Exponentiation (Iterative $a^b$)

### Problem Statement
Compute the value of $a$ raised to the power $b$ ($a^b$) iteratively in $O(\log b)$ time.
- **Input:** Base `a` and exponent `b`.
- **Output:** Result of $a^b$.

### Intuition
We can express the exponent $b$ in binary. For each bit in $b$:
- If the bit is 1, multiply our accumulator `ans` by `a`.
- Square `a` (`a = a * a`) for the next bit position.
- Shift $b$ right by 1 bit (`b = b / 2`).

### Approach
1. Initialize `ans = 1`.
2. While `b > 0`:
   - If `b % 2 != 0` (odd bit set), multiply `ans` by `a`.
   - Square the base: `a = a * a`.
   - Divide `b` by 2: `b = b / 2`.
3. Return `ans`.

### Step-by-Step Algorithm
1. If `b == 0`, return 1.
2. If `b == 1`, return `a`.
3. Initialize `ans = 1`.
4. While `b > 0`:
   - If `b % 2 != 0`, set `ans = ans * a`.
   - Set `a = a * a`.
   - Set `b = b / 2`.
5. Return `ans`.

### Dry Run
Input: `a = 2`, `b = 9`.
- **Cycle 1:** `b = 9` (odd) $\rightarrow$ `ans = 1 * 2 = 2`. `a = 2 * 2 = 4`. `b = 9 / 2 = 4`.
- **Cycle 2:** `b = 4` (even) $\rightarrow$ `ans = 2`. `a = 4 * 4 = 16`. `b = 4 / 2 = 2`.
- **Cycle 3:** `b = 2` (even) $\rightarrow$ `ans = 2`. `a = 16 * 16 = 256`. `b = 2 / 2 = 1`.
- **Cycle 4:** `b = 1` (odd) $\rightarrow$ `ans = 2 * 256 = 512`. `a = 256 * 256 = 65536`. `b = 1 / 2 = 0`.
- Loop terminates since `b == 0`.
- **Output:** Returns `512`

### Time Complexity
$O(\log b)$ as $b$ is halved in each step.

### Space Complexity
$O(1)$ auxiliary space.

### Edge Cases
- $b = 0$.

### Pattern
Recursion / Mathematics

### Difficulty
Medium

### Interview Tips
- Mention that the iterative version is preferred over the recursive version in production code as it does not consume call stack memory ($O(1)$ space).

---

## L34: Bubble Sort Recursive

### Problem Name
Recursive Bubble Sort

### Problem Statement
Sort an unsorted array of integers in ascending order recursively using Bubble Sort.
- **Input:** Reference to an array `arr` and current `size` to be sorted.
- **Output:** Modifies the array to be sorted.

### Intuition
To sort recursively using Bubble Sort:
- Make one complete pass to bubble the largest element of the current subarray `arr[0 ... size-1]` to the end.
- Recursively sort the remaining subarray `arr[0 ... size-2]`.
- Base case is when `size == 1`, meaning the subarray is already sorted.

### Approach
1. **Base Case:** If `size == 1`, return.
2. **Pass Step:** Loop `j` from 0 to `size - 2`. If `arr[j] > arr[j + 1]`, swap them.
3. **Recursive Step:** Call `bubbleSortRecursive(arr, size - 1)`.

### Step-by-Step Algorithm
1. If `size == 1`, return.
2. Loop `j` from 0 to `size - 2`:
   - If `arr[j] > arr[j + 1]`:
     - Swap `arr[j]` and `arr[j + 1]`.
3. Call `bubbleSortRecursive(ref arr, size - 1)`.

### Dry Run
Input: `arr = [5, 4, 3, 2]`, `size = 4`.
- **Call 1 (size = 4):**
  - Loop bubble: swaps adjacent values $\rightarrow$ Array becomes `[4, 3, 2, 5]` (5 is placed).
  - Call `bubbleSortRecursive(arr, 3)`.
- **Call 2 (size = 3):**
  - Loop bubble: swaps adjacent values $\rightarrow$ Array becomes `[3, 2, 4, 5]` (4 is placed).
  - Call `bubbleSortRecursive(arr, 2)`.
- **Call 3 (size = 2):**
  - Loop bubble: swaps adjacent values $\rightarrow$ Array becomes `[2, 3, 4, 5]` (3 is placed).
  - Call `bubbleSortRecursive(arr, 1)`.
- **Call 4 (size = 1):**
  - Base case reached $\rightarrow$ Returns.
- **Output:** Sorted array `[2, 3, 4, 5]`.

### Time Complexity
$O(N^2)$ due to nested recursion and loop.

### Space Complexity
$O(N)$ stack space due to recursion depth.

### Edge Cases
- Already sorted array.

### Pattern
Recursion / Sorting

### Difficulty
Easy

### Interview Tips
- Recursive sorting algorithms are helpful exercises to understand recursion, but in practice, iterative versions or divide-and-conquer sorts (like Merge Sort or Quick Sort) are used.

---

## SubSetAndSequence: Bit Manipulation Power Set

### Problem Name
Power Set / All Subsets using Bit Masking

### Problem Statement
Given an array of integers, generate all possible subsets (the power set) of the array using bit manipulation.
- **Input:** An array of integers `arr`.
- **Output:** A 2D array containing all possible subsets.

### Intuition
An array of size $N$ has $2^N$ possible subsets. We can map each subset to a binary number from $0$ to $2^N - 1$. For any binary number $i$:
- If the $j$-th bit of $i$ is set (i.e. `(i & (1 << j)) != 0`), it means the element `arr[j]` is included in this subset.
- If it is 0, `arr[j]` is excluded.
This allows us to generate all subsets iteratively using bit masking.

### Approach
1. Calculate total subsets: `n = 2^(arr.Length)`.
2. Initialize a 2D array `ans` of size `n`.
3. Loop `i` from 0 to `n - 1`:
   - Initialize a list `temp`.
   - Loop `j` from 0 to `arr.Length - 1`:
     - If `(i & (1 << j)) != 0`, add `arr[j]` to `temp`.
   - Store `temp.ToArray()` in `ans[i]`.
4. Return `ans`.

### Step-by-Step Algorithm
1. Compute `n = 2^arr.Length`.
2. Initialize `ans = new int[n][]`.
3. Loop `i` from 0 to `n - 1`:
   - Initialize list `temp`.
   - Loop `j` from 0 to `arr.Length - 1`:
     - If `(i & (1 << j)) != 0`:
       - Add `arr[j]` to `temp`.
   - Set `ans[i] = temp.ToArray()`.
4. Return `ans`.

### Dry Run
Input: `arr = [1, 2]`. Length = 2, $2^2 = 4$ subsets.
- **i = 0 (binary 00):** $j=0, 1$ bits not set $\rightarrow$ `ans[0] = []`.
- **i = 1 (binary 01):** $j=0$ (1st bit) is set $\rightarrow$ `ans[1] = [1]`.
- **i = 2 (binary 10):** $j=1$ (2nd bit) is set $\rightarrow$ `ans[2] = [2]`.
- **i = 3 (binary 11):** $j=0, 1$ bits set $\rightarrow$ `ans[3] = [1, 2]`.
- **Output:** `[[], [1], [2], [1, 2]]`

### Time Complexity
$O(N \cdot 2^N)$ since we have $2^N$ subsets and we scan $N$ bits for each subset.

### Space Complexity
$O(N \cdot 2^N)$ to store all subsets.

### Edge Cases
- Empty array.

### Pattern
Bit Manipulation

### Difficulty
Medium

### Interview Tips
- The bit manipulation approach is clean and avoids recursion overhead. It is highly valued in interviews for its simplicity and iterative nature.

---

## SubSetAndSequence: Recursive Power Set

### Problem Name
Power Set / All Subsets using Recursion

### Problem Statement
Generate all possible subsets (the power set) of an integer array recursively.
- **Input:** An array of integers `arr`.
- **Output:** A list of lists containing all subsets.

### Intuition
For each element, we have two choices:
1. **Exclude** the element: proceed to the next index without adding it to the current subset.
2. **Include** the element: add it to the current subset and proceed to the next index.
We use backtracking to explore both choices recursively.

### Approach
1. Create a helper recursive function `GiveAllSubSetsRecursive` taking `arr`, a temporary `output` list, current `index`, and the list of lists `ans`.
2. **Base Case:** If `index >= arr.Length`, add a copy of `output` to `ans` and return.
3. **Exclude Branch:** Call the function with `index + 1`.
4. **Include Branch:**
   - Add `arr[index]` to `output`.
   - Call the function with `index + 1`.
   - **Backtrack:** Remove the last element from `output` before returning.

### Step-by-Step Algorithm
1. Initialize `ans` and `output` lists.
2. Call `GiveAllSubSetsRecursive(arr, output, 0, ans)`.
3. Inside `GiveAllSubSetsRecursive(arr, output, index, ans)`:
   - If `index >= arr.Length`:
     - Add a copy of `output` to `ans`.
     - Return.
   - Call `GiveAllSubSetsRecursive(arr, output, index + 1, ans)` (Exclude).
   - Add `arr[index]` to `output`.
   - Call `GiveAllSubSetsRecursive(arr, output, index + 1, ans)` (Include).
   - Remove `arr[index]` from `output`. (Backtrack)

### Dry Run
Input: `arr = [1, 2]`.
- Call `(0, [])`:
  - Exclude 1: Call `(1, [])`:
    - Exclude 2: Call `(2, [])` $\rightarrow$ Base case: Add `[]`.
    - Include 2: Add 2 $\rightarrow$ Call `(2, [2])` $\rightarrow$ Base case: Add `[2]`. Remove 2.
  - Include 1: Add 1 $\rightarrow$ Call `(1, [1])`:
    - Exclude 2: Call `(2, [1])` $\rightarrow$ Base case: Add `[1]`.
    - Include 2: Add 2 $\rightarrow$ Call `(2, [1, 2])` $\rightarrow$ Base case: Add `[1, 2]`. Remove 2.
    - Remove 1.
- **Output:** `[[], [2], [1], [1, 2]]`

### Time Complexity
$O(2^N)$ since there are $2^N$ subsets and each path runs in constant time (excluding copying the output list which takes $O(N)$). Total time: $O(N \cdot 2^N)$.

### Space Complexity
$O(N)$ stack space due to recursion depth.

### Edge Cases
- Empty array.

### Pattern
Recursion / Backtracking

### Difficulty
Medium

### Interview Tips
- Remind the interviewer that copying the list `new List<int>(output)` is necessary because `output` is a shared reference, and not copying it would result in storing reference links to an empty list at the end.

---

## SubSetAndSequence: Recursive Subsequences

### Problem Name
Recursive String Subsequences

### Problem Statement
Generate all possible subsequences of a string recursively using backtracking.
- **Input:** String `str`.
- **Output:** A list containing all subsequences of `str`.

### Intuition
This is identical to the subset inclusion-exclusion logic, formulated for strings.
For each character in the string, we recurse once by excluding the character and once by including the character.

### Approach
1. Initialize an empty list `ans`.
2. Call `GiveAllSecquencesRecursive(str, "", 0, ans)`.
3. In `GiveAllSecquencesRecursive(str, op, i, ans)`:
   - If `i >= str.Length`, add `op` to `ans` and return.
   - **Exclude Branch:** Recurse with index `i + 1` and `op`.
   - **Include Branch:**
     - Add `str[i]` to `op`.
     - Recurse with index `i + 1` and `op`.
     - **Backtrack:** Remove the last character from `op`.

### Step-by-Step Algorithm
1. Initialize `ans` list.
2. Call `GiveAllSecquencesRecursive(str, "", 0, ans)`.
3. Inside `GiveAllSecquencesRecursive(str, op, i, ans)`:
   - If `i >= str.Length`:
     - Add `op` to `ans`.
     - Return.
   - Call `GiveAllSecquencesRecursive(str, op, i + 1, ans)` (Exclude).
   - Set `op = op + str[i]`.
   - Call `GiveAllSecquencesRecursive(str, op, i + 1, ans)` (Include).
   - Set `op = op.Substring(0, op.Length - 1)`. (Backtrack)

### Dry Run
Input: `str = "ab"`
- Call `("", 0)`:
  - Exclude 'a': Call `("", 1)`:
    - Exclude 'b': Call `("", 2)` $\rightarrow$ Add `""`.
    - Include 'b': Call `("b", 2)` $\rightarrow$ Add `"b"`.
  - Include 'a': Call `("a", 1)`:
    - Exclude 'b': Call `("a", 2)` $\rightarrow$ Add `"a"`.
    - Include 'b': Call `("ab", 2)` $\rightarrow$ Add `"ab"`.
- **Output:** `["", "b", "a", "ab"]`

### Time Complexity
$O(2^N)$ where $N$ is string length.

### Space Complexity
$O(N)$ stack space.

### Edge Cases
- Empty string.

### Pattern
Recursion / Backtracking

### Difficulty
Medium

### Interview Tips
- Backtracking is demonstrated here by restoring the string state `op = op.Substring(...)` after the inclusion recursive call finishes.

---

## Summary Table

Below is the summary of all the Data Structures & Algorithms problems documented:

| Problem No | Problem Name | Pattern | Difficulty | Time Complexity | Space Complexity |
| :--- | :--- | :--- | :--- | :--- | :--- |
| L_31 | Missing Element of Array | Arrays | Easy | $O(N)$ | $O(1)$ |
| L_32 | Maximum Subarray Sum (Kadane's) | Arrays | Medium | $O(N)$ | $O(1)$ |
| L_32 | Maximum Subarray Sum (Brute Force) | Arrays | Easy | $O(N^2)$ | $O(1)$ |
| L_33 | Row-wise Sum of 2D Matrix | Matrix | Easy | $O(R \cdot C)$ | $O(R)$ |
| L_33 | Print 2D Array in Wave Form | Matrix | Medium | $O(R \cdot C)$ | $O(1)$ |
| L_33 | Transpose of a Matrix | Matrix | Easy | $O(R \cdot C)$ | $O(R \cdot C)$ |
| L_34 | Rotate Matrix by 90 Degrees | Matrix | Medium | $O(N^2)$ | $O(N^2)$ |
| L_34 | Spiral Print of a Matrix | Matrix | Medium | $O(R \cdot C)$ | $O(1)$ |
| L_35 | Selection Sort | Sorting | Easy | $O(N^2)$ | $O(1)$ |
| L_35 | Bubble Sort | Sorting | Easy | $O(N^2)$ | $O(1)$ |
| L_35 | Insertion Sort | Sorting | Easy | $O(N^2)$ | $O(1)$ |
| L_36 | Standard Binary Search | Binary Search | Easy | $O(\log N)$ | $O(1)$ |
| L_37 | Lower Bound of Target | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_37 | Upper Bound of Target | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_38 | Peak Index in Mountain Array | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_39 | Find Pivot in Rotated Sorted Array | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_39 | Search in Rotated Sorted Array | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_40 | Square Root with Precision | Binary Search on Answer | Medium | $O(\log(\text{num} / \text{precision}))$ | $O(1)$ |
| L_41 | Allocate Books | Binary Search on Answer | Hard | $O(N \log(\text{Sum of Pages}))$ | $O(1)$ |
| L_42 | Painter's Partition | Binary Search on Answer | Hard | $O(N \log(\text{Sum of Boards}))$ | $O(1)$ |
| L_43 | Aggressive Cows | Binary Search on Answer | Medium | $O(N \log(\text{MaxStall} - \text{MinStall}))$ | $O(1)$ |
| L_44 | EKO Wood Cutting Optimization | Binary Search on Answer | Medium | $O(N \log(\text{MaxHeight}))$ | $O(1)$ |
| L_45 | PRATA Cook Parathas | Binary Search on Answer | Hard | $O(C \sqrt{T} \log T)$ | $O(1)$ |
| L_46 | Search in Nearly Sorted Array | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_47 | Single Element in Sorted Array | Binary Search | Medium | $O(\log N)$ | $O(1)$ |
| L_50 | Search in Unbounded Sorted Array | Binary Search | Medium | $O(\log \text{target})$ | $O(1)$ |
| L_51 | Reverse Words in a String | Strings | Medium | $O(N)$ | $O(N)$ |
| L_51 | Max Occurring Character (Map) | Hashing | Easy | $O(N)$ | $O(U)$ |
| L_51 | Max Occurring Character (Array) | Frequency Array | Easy | $O(N)$ | $O(1)$ |
| L_52 | Remove Occurrences of Substring | Strings | Medium | $O(N \cdot M)$ | $O(N)$ |
| L_52 | Permutation in String | Sliding Window | Medium | $O(N \cdot M)$ | $O(M)$ |
| L_52 | Valid Parentheses | Stack | Easy | $O(N)$ | $O(N)$ |
| L_53 | String Compression | Strings | Medium | $O(N)$ | $O(N)$ |
| L_53 | Longest Substring Without Repeating | Sliding Window | Medium | $O(N)$ | $O(U)$ |
| L_54 | Recursion Print N to 1 | Recursion | Easy | $O(N)$ | $O(N)$ |
| L_54 | Recursion Print 1 to N | Recursion | Easy | $O(N)$ | $O(N)$ |
| L_54 | Recursion Sum of N | Recursion | Easy | $O(N)$ | $O(N)$ |
| L_54 | Reverse Array Recursively | Recursion | Easy | $O(N)$ | $O(N)$ |
| L_54 | Recursive Array Min Max | Recursion | Easy | $O(N)$ | $O(N)$ |
| L_54 | Recursive Binary Search | Recursion | Easy | $O(\log N)$ | $O(\log N)$ |
| L_54 | Count Occurrences Recursively | Recursion | Easy | $O(N)$ | $O(N)$ |
| L_54 | Reverse Number Recursively | Recursion | Easy | $O(\log_{10} N)$ | $O(\log_{10} N)$ |
| L_56 | Climbing Stairs | Recursion | Medium | $O(2^N)$ | $O(N)$ |
| L_59 | Subsequences of a String | Recursion | Medium | $O(2^N)$ | $O(N)$ |
| L_60 | House Robber | Recursion | Medium | $O(2^N)$ | $O(N)$ |
| L_61 | Coin Change II | Recursion | Medium | $O(2^N)$ | $O(N)$ |
| L_65 | Jump Game | Greedy | Medium | $O(N)$ | $O(1)$ |
| L_70 | Permutations of String (Slice) | Recursion | Medium | $O(N! \cdot N)$ | $O(N)$ |
| L_38 | Letter Combinations of Phone Number | Backtracking | Medium | $O(4^N \cdot N)$ | $O(N)$ |
| L_39 | Permutations of String (Swap) | Backtracking | Medium | $O(N! \cdot N)$ | $O(N)$ |
| MyLinkedList | Insert at Head | Linked List | Easy | $O(1)$ | $O(1)$ |
| MyLinkedList | Insert at Tail | Linked List | Easy | $O(1)$ | $O(1)$ |
| MyLinkedList | Insert at Position | Linked List | Easy | $O(P)$ | $O(1)$ |
| MyLinkedList | Reverse List (Iterative) | Linked List | Easy | $O(N)$ | $O(1)$ |
| MyLinkedList | Reverse List (Recursive) | Linked List | Easy | $O(N)$ | $O(N)$ |
| MyLinkedList | Find Middle (Iterative) | Linked List | Easy | $O(N)$ | $O(1)$ |
| MyLinkedList | Find Middle (Recursive) | Linked List | Easy | $O(N)$ | $O(N)$ |
| MyLinkedList | Reverse Nodes in k-Group | Linked List | Hard | $O(N)$ | $O(N / k)$ |
| L34 | String Reversal Recursive | Recursion | Easy | $O(N^2)$ | $O(N)$ |
| L34 | Check Palindrome Recursive | Recursion | Easy | $O(N)$ | $O(N)$ |
| L34 | Power $a^b$ Recursive | Recursion | Easy | $O(\log b)$ | $O(\log b)$ |
| L34 | Power $a^b$ Iterative | Recursion | Easy | $O(\log b)$ | $O(1)$ |
| L34 | Bubble Sort Recursive | Recursion | Easy | $O(N^2)$ | $O(N)$ |
| SubSetAndSequence | Bit Masking Power Set | Bit Manipulation | Medium | $O(N \cdot 2^N)$ | $O(N \cdot 2^N)$ |
| SubSetAndSequence | Recursive Power Set | Backtracking | Medium | $O(2^N)$ | $O(N)$ |
| SubSetAndSequence | Recursive Subsequences | Backtracking | Medium | $O(2^N)$ | $O(N)$ |
