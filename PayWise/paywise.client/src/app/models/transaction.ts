export interface Transaction {
    transactionId: number;
    transactionDate: string;
    paymentDate: string;
    amount: number;
    walletId?: number;
    transactionType: string;
  }
  