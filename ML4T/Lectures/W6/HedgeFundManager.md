# So you want to be a hedge fund manager?

## Types of funds

- ETF: Exchange Traded Funds กองทุนรวม
  - very much like stocks
  - buy/sell like stocks on the stock exchange
  - represents baskets of stocks or bonds etc.
  - transparent and very liquid (ease at someone can buy and sell)
  - multiple stocks instead of a single stock
- Mutual Funds กองทุนรวม
  - similar to ETF in the sense that they have goal to track S&P500
  - only buy and sell mutual fund at the end of the day
  - don't disclosed what they are holding regularly
  - quarterly disclosure
  - less transparent
- Hedge Fund กองทุนบริหารความเสี่ยง
  - not transparent at all
  - buy/sell by agreement (secretly)
  - no disclosure
  - leave money for a long time
  - can't take all money out at the same time
  - more revenue
  - typically no more than 100 investors

## Examples

- VTINX = Mutual Funds
- DSUM = ETF
- FAGIX = Mutual Funds
- Bridgewater Pure Alpha = Hedge Fund
- SPLV = ETF
- Typically a mutual fund has 5 letters, ETF has 3-4 letters

## Incentives for fund managers: How are they compensated?

- Assets Under Management (AUM) = How much money has been managed by the fund
- ETFs
  - According to Expense Ratio: 0.01% to 1.00% of AUM
- Mutual Funds
  - According to Expense Ratio: 0.5% to 3.00% o AUM
- Hedge Funds
  - "Two and Twenty" = 2% of AUM + 20% of the profit
  - e.g. AUM = 100M with a profit of 15% this year
  - a manager gets 100M _ 0.02 + 15M _ 0.2 = 5M

![Incentives](images/incentives.png)

## How funds attract investors for a hedgefund

- Individuals - the riches
- Institutions - university foundation
- Funds of funds - bank,
- Track record
- Simulation + Story (or backtest strategy)
- Good portfolio fit

## Hedge fund goals and metrics

- Goals
  - beat a benchmark
  - absolute return - provide possitive returns no matter what
    - long - bet positive on stocks they think are gonna go up
    - short - bet negative on stocks they think are gonna go down
  - slow but steady
  - when market get a big hit, they often don't
- Metrics
  - Cumulative return = (val[-1] / val[0]) - 1
  - Volatility = daily_rets.std()
  - Risk/Reward (sharpe ratio) = sqrt(252) \* [mean(daily_rets - rf) / daily_rets.std()]

  ## How to evaluate a company value

  ![worth](images/worth.png)
  - Intrinsic value based on the value of the company as estimated by dividend (if we own 1 share of stock we gonna get some amount of dividends accumulate in the future)
  - Book value based on the asset that the company own
  - Market cap based on the value of the stock on the market and how many shares are standing

## The value of a future dollar

![dollarvalue](images/dollarvalue.png)

- a dollar in the future worths less
- PV = FV / (1 + IR)^i
- PV = Present Value
- FV = Future Value
- i = how far in the future this will deliver
- IR = Interest Rate
- DR = The discount rate is higher if you trust the company less
- Intrinsic Value = FV / DR
  ![intrinsicvalue](images/intrinsicvalue.png)

## Book Value

- Total assets minus intangible assets and liabilities
- intangible = hard to calculate e.g. value of the brand, patents
  ![bookvalue](images/bookvalue.png)
- total assets = 40 + 15 = 55
- intangible = 15
- liabilities = 10
- book value = 55-15-10 = 30

## Market captitalization

- to let the market decide
- market cap = #shares \* price

## Compute Company Value
- Book Value: 80 M
- Intrinsic: 20 M
- Market Cap: 75 M
- Ignoring the intrinsic value, if you buy the entire company off the market (for $75M) and immediately sell it for its book value ($80M), you have a $5M profit right there! 
- Even if you are buying some stocks (instead of the whole company), the stock price is expected to increase (as it is currently undervalued).
- Stocks are typically not going too low from the book value