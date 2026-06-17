# Random Seeds

'''
Setting a random seed initializes the random number generator to a particular state, 
which then makes all following calls to random() predictable.  
The following examples demonstrate.  In the window below.  
Notice if you run the code multiple times, you will get different outputs.

Random Numbers with no Seed:

'''
import random
out = []
for i in range(10):
    out.append(random.randint(0, 10))
print(out)

'''
Now if you set a seed, notice that every time you run the code, you will always get the same result.

Setting a Seed:

'''
import random
random.seed(1)
out = []
for i in range(10):
    out.append(random.randint(0, 10))
print(out)
'''
First, I want to point out that every time you set a seed, the random number generator resets its state and generates the same result set.  That does not mean it generates the same number every time random is called.

Also notice the above code uses the random library and not numpy.random.  These are two different random number generators.  If you now call numpy.random() you will not get predictable results.  You would have to call np.random.seed() in order to initialize numpy's random library to a predictable state.

Why does this Help?
The reason you might want to set a seed is to make debugging easier.  Let's assume that I have a program that I'm trying to debug:
'''

import random
out = []
for i in range(1000):
    d = random.randint(0, 10) + random.randint(0, 10) + random.randint(0, 10)
    n = random.randint(0, 10)
    out.append(n/d)

'''
It might be pretty easy to spot why this code will sometimes generate an error even without running it, but you can see that there might be a case where the code is not so straight forward. 

If we assume we don't already know the error, how would you debug this?  There are a number of ways.  Using exception handling here might be a good one, but what if there is some kind of bug that isn't throwing an error.  When the bug is inconsistent, it makes it hard to set a breakpoint to see what's going on.  If you were to set a random seed (or cycle through different seeds with multiple runs of the program) that reliably causes the error in question, the code becomes much easier to debug.  You could, for example, use print statements to print out the index variable, i above so that you know how many iterations of the for loop occur, and then set a conditional breakpoint so you can step through the code at the point of the error (see my video on debugging for tips on using the debugger).

Misconceptions
I've heard a few misconceptions about random seeds.  Here are a few, and why they're wrong:

A larger random seed means more "randomness".  
This is not true.  I think it helps to imagine setting a random seed is like a hash function.  Tiny variation in the seed used will result in a completely different output.

Random seeds close together result in similar output.
Also not true.  See above.

If I set a random seed, I will always get the same number back.
This was discussed above.  Random seeds will reset the random number generator.  I imagine it like there is a pre-generated list of random numbers.  Setting the random seed starts over at the beginning of this list.  Every time you get a random number, the random number generator will advance the position of that list.

How this Applies to You
Another question we frequently get is something along the lines of, "I have a 'bad seed'.  My code works with some random seeds, but doesn't work with my GTID.  Can I pick a different seed?"  The answer here is no.  If your code does not work with a particular seed, the odds are there is an issue with the code, not the random numbers.  

Is it possible that you get exactly the worst results by picking randomly, for example, sampling the same row 60 times from a dataset if you need to draw 60 out of 100 rows with replacement?  Sure, in the same way that it's also possible to get attacked by a shark, get struck by lightning, and win the lottery all in the same day.  The algorithms we use that involve randomness are designed to use random numbers, and they use so many that outliers and anomalies quickly get overwhelmed with random noise.  Think back to P1 when using 10 runs v. 1000 runs.

What if I Get Better Results using a Different Seed?
Let me be clear: cherry picking a random seed to get better results for a paper is academically dishonest and in the real world could be fraud.  Do not do this.

Yes, this is just a class project, but as long as you meet stated requirements, you aren't going to get a higher grade for better performance.  Also, think about how this might actually play out.  If you wrote a trading algorithm that only works on past data with a certain seed, how confident would you be in your trading algorithm?  If you worked for a hedge fund, are you going to tell your boss that your strategy is guaranteed to work as long as real life behaves like seed "803877463"?

There are parameters of a model you can tune (learning rate, leaf size, etc.), but the random seed is not one of them.  Random seeds are often used as a debugging tool, but they can also be used to make sure your results are reproducible. 
'''