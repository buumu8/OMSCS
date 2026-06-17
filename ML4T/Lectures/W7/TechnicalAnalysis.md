# Technical Analysis (Price or Volume)

- fundamental analysis: estimate value of a company by looking aspect of it. E.g. if price below its value, buy it
- technical analysis: don't care about value of a company instead they look for pattern and trend in stock price
- technical analysis look only price and volume
- compute statistics called indicators
- indicators are heuristics for buy and sell
- the moving average of the price is technical indicator
- the percent change in volume is a technical indicator
- the price to earnings ratio is a fundamental indicator
- the intrinsic value is a fundamental indicator

![technical](images/technical.png)

## Technical indicators
- momentum
- simple moving average (SMA)
- bollinger Bands

## Momentum
- talks about how many days that we're in
- momentum is price of that day divided by price of the day before minus 1
- usually in the range of -0.5 to +0.5
![momentum](images/momentum.png)

## Simple moving average (SMA)
- look backs n-day
- this is called n-day window
- SMA looks like a smooth value of price
- looks for day that price cross into SMA
- can combine with momentum and SMA cross
- can be used as a proxy for value which gives arbitrage opportunity
- range from -0.5 to +0.5
![SMA](images/SMA.png)

## Bollinger Bands
- low and high volatility
- use standard divisions
- add a band above and below SMA (Simple moving average)
- look for cross from outside to inside
- if price goes outside of the lower band and cross back => Buy
- if price goes outside of the upper band and cross back => Sell
- range -1.0 to 1.0
![bollinger](images/bollinger.png)
![bollinger2](images/bollinger2.png)

## Normalization
- SMA -0.5 to +0.5
- momentum -0.5 to +0.5
- BB -1.0 to +1.0
- PE ratio 1 to 300 (fundamental factor)
- normalization makes these into the range of -1 to +1
- normed = (values - mean) / values.std()
![normalization](images/normalization.png)