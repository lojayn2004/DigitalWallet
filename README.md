# DigitalWallet


## Assumtions and requiremebts because requiremnent aew too vague

### Send Money

1) in send money oth sender and reciever accounts must be register in the digital wallet 

2) both accounts should have the same cureency

3) sender balance should be greater than requetss money

4) update the sender balance after sending by contacting the bank to know the balance (bec if the operation failed)



### Receive Money

1) Account mUst be found in didgital found and is send by service through the webbhook
 
2) processing is sent to background job to respond directly 200 ok to teh external serviece to avoid the exterbal service to retryyyyyy

3) he webhook can contain multiple transactions in a single call. 
i assumed they are in the same line seperated by \n
