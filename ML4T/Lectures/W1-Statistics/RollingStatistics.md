# Rolling Statistics

- Different to Global Statistics
- takes snapshots over window e.g. 20 days
- do statistics (mean, std, mode etc.) over those windows
- Rolling mean may be represent true underline price of a stock
- and the significance deviation from that results in return of the mean.
- This indicates a buying opportunity
- A challenge is to know when is that the deviation significant enough to buy a stock

![Rolling mean](images/rolling_mean.png)

# Which Statistics might we use to discover buy and sell signal?

- The answer is rolling standard deviation.

![Which Statistics](images/which_statistics.png)

# Bollinger bands

- Look at the recent volatility of the stock over the graph
- if it very volatile, we might discard movement above and below the mean
- else we should pay attention.
- add a band 2 std deviation (sigma) above and below.
- if we drop below that and up back to it, "a BUY signal"
- similarly, if it punch thru the top and go back to, "a SELL signal"
- In reality, this is not practical.

![Bollinger Bands](images/bollinger_bands.png)
