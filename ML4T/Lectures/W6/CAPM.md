# The Capital Assets Pricing Model (CAPM)

## Definition of a portfolio

- portfolio: a weighted set of assets
- they add to 100% (sum of the absolute value of the weight = 1.0)
  ![portfolio](images/portfolio.png)
  ![portfolio2](images/portfolio2.png)

## The market portfolio

- S&P 500 (an index that broadly cover the largest stocks)
- most important indexs are cap weighted (market cap)
- some stock has strong effect (e.g. AAPL )

## The CAPM equation

- r(t) = beta \* return_on_the_market(t) + alpha(t)
- CAPM = market + residual
- each stock has different beta
- the expectation of alpha is zero
  ![capm](images/capm.png)

## CAPM (passive) vs. Active Management

- passive: buy an index and then hold (sit on it and let it grows)
- active: pick stocks and consider it either overweight or underweight (they picks different weight on different stocks)
- both active and passice consider the same beta (refer to the market)
- CAPM(passive) says that alpha is random(you can't predicted) but on average it value gonna be zero
- Active believes they can predicts alpha (either go up or down relative to the market)

## CAPM for portfolios

![CAPM for portfolio](images/portfolio_capm.png)

- for upward markets we want larger beta, so that we can ride the surge
- in downward markets we want smaller beta, so that we don't suffer much

## Key Takeaways

- IN CAPM, alpha is random and on average is zero
- The only way to beat market is choosing Beta
  - choose high beta in up market
  - chose low beta in down market
- CAPM says you can't beat market, but we don't believe so

## Arbitrage Pricing Theory (APT)

- CAPM = Ocean
- a particular stock might have some exposure to some aspect of the market
- thus, beta composes of different factors (gives more accurate forecast)

## Two stock scenario

- stock A: predict +1% over market in the next 10 days and beta = 1.0
- stock B: predict -1% below market in the next 10 days and beta = 2.0
- introduce the idea of short and long
- you short the stock that you think gonna go down
- you long the stock that you think it gonna go up

![twostock](images/twostock.png)
![twostock2](images/twostock2.png)
![twostock3](images/twostock3.png)

- the takeaway is even if we have perfect alpha and perfect beta, if we are not careful about how we allocate money, we can still lose
- The CAPM can fix this!

## Two stock CAPM math
![twostockMath](images/twostockMath.png)
![twostockMath2](images/twostockMath2.png)

## Key Takeaways
- CAPM enables minimize market risk (Beta of portfolio = 0)