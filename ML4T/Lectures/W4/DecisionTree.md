# Decision Tree

- can be used for both regression and classification
- decision nodes and leaves
- one is a root node
- inside a decision node, there are binay questions

## What makes up a decision tree

- Factors: X1, X2, X3, ...
- Labels: Y
- nodes:
  - factor used
  - split value
  - left link
  - right link
- root
- leaves

## Excel

- Each row represents the values of each stock on a particular day
- for each day might have 500 rows
- we don't necessary use all the factors in the decision tree

## Data Structures

-![Decision Tree](images/decision_tree.png)

- 2d nddarray

| factor | split val | left | right |
| ------ | --------- | ---- | ----- |
| 11     | 10.0      | 1    | 8     |
| 2      | 0.5       | 2    | 5     |
| 10     | 0.5       | 3    | 4     |
| -1     | 3         | -1   | -1    |
| -1     | 4         |
| 8      | 1.0       |
| -1     | 3         |
| -1     | 4         |
| 11     |

- left and right indicates row number (or node number)
- -1 means leaf node
- uses preorder
- you might need relative number to reference instead of absolute numbers

## Facts

- Decision trees are slow at building time
- only log_2(questions) to find answers (for a balanced tree)

## How to build a decision tree from data

- not all factors included in the tree
- we can reuse factors
- build decition tree using a numpy array (tabular view)
- start from root (node 0)
- leaves are special case (the SplitVal of leaf is the value of leaf)
- the root node is always the first row of the 2d nddarray

## Algorithm (Decision Tree) Quinlan approach

```python
build_tree(data):
    if data.shape[0] == 1: # if number of row = 1 => leaf only
        return [leaf, data.y, NA, NA]
    if all data.y same: # if all the labels are the same => only one answer
        return [leaf, data.y, NA, NA]
    else:
        determine best feature i to split on
        SplitVal = data[:,i].median() #determine what particular value, we gonna split on, use median to try to keep the tree balanced (height = log_base2)
        lefttree = build_tree(data[data[:,i]<=SplitVal])
        righttree = build_tree(data[data[:,i]>SplitVal])
        root = [i, SplitVal, 1, lefttree.shape[0] + 1] # left tree begins at the next row (1) (relative referenced), the right tree starts after left tree
        return (append(root, lefttree, righttree))

```

## How to determine the best feature

- starts with the feature that segregate data the best
- uses Information gain
  - Entropy (the way to measure the diversity/randomness of each group)
  - Correlation (used for this project)
  - Gini Index (a measure diveristy)
- The root node is chosen by the highest correlation factor with label y
- The splitval is computed by median

## Random Tree is faster (Cutler)

```python
build_tree(data):
    if data.shape[0] == 1: # if number of row = 1 => leaf only
        return [leaf, data.y, NA, NA]
    if all data.y same: # if all the labels are the same => only one answer
        return [leaf, data.y, NA, NA]
    else:
        determine random feature i to split on
        SplitVal = (data[random,i] + data[random,i])/2
        lefttree = build_tree(data[data[:,i]<=SplitVal])
        righttree = build_tree(data[data[:,i]>SplitVal])
        root = [i, SplitVal, 1, lefttree.shape[0] + 1] # left tree begins at the next row (1) (relative referenced), the right tree starts after left tree
        return (append(root, lefttree, righttree))

```

- pick a random number is faster than calculate correlation of each column
- for a splitvalue, instead of mean, chosing two random row and divide them by 2.
- this impair the ability of Tree for just one individual tree.
- for ensemble learner (bagging, multiple tree), this is bettwer
- a random forest is a group of tree where each tree building randomly

## Strengths and Weaknesses of decision tree learners
- Weaknesses
    - cost of learning: lost to KNN, equal to LinReg
- Strengths
    - cost of query: lost to LinReg, better than KNN
    - don't have to normalize your data