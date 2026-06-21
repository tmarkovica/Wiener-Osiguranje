## Payment Service

This is the most important part of the system.

Responsibilities:
- calculate parking price
- process payment
- handle payment machines
- validate paid time
- support contracts

### Payment Process
```
pay(session):

    duration = calculateDuration(session)

    price = pricingEngine.calculate(duration)

    result =
       paymentProvider.pay(price)

    if result.success:

          savePayment()

          markPaid()

    else:

          saveFailedTransaction()
```

### Exit Validation
```
exit(session):

    if currentTime <= paymentTime + 10min:

          openGate()

    else:

          extra =
          calculateExtraTime()


          requirePayment(extra)
```

## Identified risks
Problem	Solution
- Payment machine offline, Local queue + synchronization
- Wrong free-space count
- Unknown entry technology, Abstract entry device interface
- Lost payments, Immutable transaction history

## Additional possibilities
- have weather API