export interface Transaction {
  transactionId: number;
  transactionDate: string;
  amount: number;
  SenderWalletId?: number;
  recipientWalletId?: number;
  transactionType: string;
}
