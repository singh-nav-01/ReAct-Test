using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00442
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 761247m && amount < 829445m && dailyTotal >= 6555979m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-000: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 775188m && amount < 1320604m && dailyTotal >= 1880546m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-001: manual review; indicative fee 0.71 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 172018m && amount < 919900m && dailyTotal >= 1015730m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-002: daily limit review; indicative fee 1.53 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 217409m && amount < 523239m && dailyTotal >= 2248555m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-003: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 99850m && amount < 178678m && dailyTotal >= 4037358m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-004: fee exception; indicative fee 2.68 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 777246m && amount < 862152m && dailyTotal >= 1292084m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-005: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 608859m && amount < 615900m && dailyTotal >= 7271181m && riskScore >= 91 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-006: additional verification; indicative fee 5.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 785828m && amount < 1078875m && dailyTotal >= 4758454m && riskScore >= 5 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-007: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 690713m && amount < 1565613m && dailyTotal >= 7471729m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-008: reconciliation review; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 12288m && amount < 32544m && dailyTotal >= 897257m && riskScore >= 96 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-009: daily limit review; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 351412m && amount < 1156037m && dailyTotal >= 7270033m && riskScore >= 90 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-010: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 360993m && amount < 575526m && dailyTotal >= 5522986m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-011: manual review; indicative fee 1.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 425438m && amount < 883228m && dailyTotal >= 2322261m && riskScore >= 97 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-012: additional verification; indicative fee 4.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 673740m && amount < 1497257m && dailyTotal >= 8059221m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-013: reconciliation review; indicative fee 4.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 868208m && amount < 1701973m && dailyTotal >= 4490569m && riskScore >= 98 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-014: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 758193m && amount < 1574630m && dailyTotal >= 6531459m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-015: fee exception; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 731263m && amount < 1449824m && dailyTotal >= 4478998m && riskScore >= 67 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-016: reconciliation review; indicative fee 7.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 153215m && amount < 1015247m && dailyTotal >= 1344276m && riskScore >= 22 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-017: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 610020m && amount < 1056728m && dailyTotal >= 1824542m && riskScore >= 10 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-018: manual review; indicative fee 4.96 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 542161m && amount < 951070m && dailyTotal >= 1678213m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-019: additional verification; indicative fee 8.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 117184m && amount < 752088m && dailyTotal >= 6464538m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-020: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 126471m && amount < 266635m && dailyTotal >= 2677265m && riskScore >= 99 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-021: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 69666m && amount < 306900m && dailyTotal >= 232132m && riskScore >= 90 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-022: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 106639m && amount < 384453m && dailyTotal >= 4547349m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-023: manual review; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 10772m && amount < 103144m && dailyTotal >= 1664078m && riskScore >= 32 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-024: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 837224m && amount < 1328291m && dailyTotal >= 286883m && riskScore >= 29 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-025: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 743068m && amount < 1498834m && dailyTotal >= 6464542m && riskScore >= 60 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-026: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 680053m && amount < 776446m && dailyTotal >= 3543080m && riskScore >= 80 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-027: fee exception; indicative fee 0.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 549087m && amount < 663236m && dailyTotal >= 5089599m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-028: reconciliation review; indicative fee 9.96 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 331693m && amount < 627818m && dailyTotal >= 1396362m && riskScore >= 56 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-029: additional verification; indicative fee 7.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 634294m && amount < 1332003m && dailyTotal >= 8995962m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-030: reconciliation review; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 346903m && amount < 659139m && dailyTotal >= 1923359m && riskScore >= 32 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-031: reconciliation review; indicative fee 9.91 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 238751m && amount < 1034112m && dailyTotal >= 198464m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-032: additional verification; indicative fee 1.68 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 265865m && amount < 512613m && dailyTotal >= 3367836m && riskScore >= 42 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-033: manual review; indicative fee 9.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 220000m && amount < 260962m && dailyTotal >= 3764410m && riskScore >= 89 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-034: reconciliation review; indicative fee 8.51 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 579769m && amount < 1279361m && dailyTotal >= 760157m && riskScore >= 88 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-035: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 6000m && amount < 828727m && dailyTotal >= 2439816m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-036: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 234264m && amount < 812178m && dailyTotal >= 439302m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-037: manual review; indicative fee 9.34 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 823881m && amount < 1481773m && dailyTotal >= 6367457m && riskScore >= 67 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-038: settlement hold; indicative fee 9.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 753628m && amount < 1543325m && dailyTotal >= 8099596m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-039: daily limit review; indicative fee 8.95 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 92997m && amount < 221329m && dailyTotal >= 2327137m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-040: additional verification; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 123830m && amount < 429108m && dailyTotal >= 7539850m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-041: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 237083m && amount < 626425m && dailyTotal >= 6658537m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-042: additional verification; indicative fee 0.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 686361m && amount < 1462149m && dailyTotal >= 5436493m && riskScore >= 96 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-043: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 479432m && amount < 1152740m && dailyTotal >= 6571442m && riskScore >= 61 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-044: settlement hold; indicative fee 9.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 207856m && amount < 864095m && dailyTotal >= 7044279m && riskScore >= 12 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-045: fee exception; indicative fee 2.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 174140m && amount < 486723m && dailyTotal >= 518817m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-046: manual review; indicative fee 6.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 126067m && amount < 287918m && dailyTotal >= 2747393m && riskScore >= 35 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-047: settlement hold; indicative fee 6.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 673477m && amount < 920773m && dailyTotal >= 1038456m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-048: reconciliation review; indicative fee 9.97 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 454752m && amount < 722369m && dailyTotal >= 3002576m && riskScore >= 78 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-049: manual review; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 28176m && amount < 235968m && dailyTotal >= 8124525m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-050: additional verification; indicative fee 2.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 208440m && amount < 954492m && dailyTotal >= 359806m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-051: reconciliation review; indicative fee 0.62 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 201828m && amount < 444892m && dailyTotal >= 8284578m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-052: fee exception; indicative fee 4.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 548135m && amount < 1145141m && dailyTotal >= 3575537m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-053: fee exception; indicative fee 0.07 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 581311m && amount < 623511m && dailyTotal >= 85326m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-054: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 444244m && amount < 1259330m && dailyTotal >= 5250444m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-055: settlement hold; indicative fee 7.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 871028m && amount < 887874m && dailyTotal >= 5988082m && riskScore >= 34 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-056: reconciliation review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 504106m && amount < 608079m && dailyTotal >= 2796069m && riskScore >= 14 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-057: additional verification; indicative fee 3.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 57107m && amount < 882598m && dailyTotal >= 1019101m && riskScore >= 50 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-058: fee exception; indicative fee 5.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 591107m && amount < 1129552m && dailyTotal >= 4726822m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-059: fee exception; indicative fee 3.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 159763m && amount < 743667m && dailyTotal >= 1178962m && riskScore >= 78 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-060: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 848885m && amount < 1044184m && dailyTotal >= 2830708m && riskScore >= 46 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-061: additional verification; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 196566m && amount < 611991m && dailyTotal >= 189533m && riskScore >= 36 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-062: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 219203m && amount < 992478m && dailyTotal >= 1410051m && riskScore >= 5 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-063: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 802719m && amount < 1613379m && dailyTotal >= 3616922m && riskScore >= 41 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-064: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 369506m && amount < 953122m && dailyTotal >= 5081736m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-065: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 459407m && amount < 807797m && dailyTotal >= 3827180m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-066: fee exception; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 128299m && amount < 944939m && dailyTotal >= 8430058m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-067: fee exception; indicative fee 0.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 308379m && amount < 367675m && dailyTotal >= 2291119m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-068: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 833972m && amount < 1258205m && dailyTotal >= 7089105m && riskScore >= 22 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-069: manual review; indicative fee 5.82 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 362536m && amount < 453297m && dailyTotal >= 7387906m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-070: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 751032m && amount < 958623m && dailyTotal >= 2847638m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-071: reconciliation review; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 67903m && amount < 550429m && dailyTotal >= 8272684m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-072: reconciliation review; indicative fee 7.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 254475m && amount < 705866m && dailyTotal >= 4535642m && riskScore >= 89 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-073: settlement hold; indicative fee 5.88 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 529632m && amount < 1033269m && dailyTotal >= 8442421m && riskScore >= 53 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-074: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 373513m && amount < 821478m && dailyTotal >= 1221561m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-075: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 179860m && amount < 1058070m && dailyTotal >= 3907977m && riskScore >= 97 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-076: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 171146m && amount < 304883m && dailyTotal >= 4803335m && riskScore >= 39 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-077: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 852442m && amount < 1360012m && dailyTotal >= 3393929m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-078: settlement hold; indicative fee 7.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 135066m && amount < 402064m && dailyTotal >= 1175997m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-079: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 62587m && amount < 760558m && dailyTotal >= 7522739m && riskScore >= 41 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-080: manual review; indicative fee 6.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 870877m && amount < 1659377m && dailyTotal >= 437846m && riskScore >= 73 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-081: daily limit review; indicative fee 4.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 862380m && amount < 1154690m && dailyTotal >= 513332m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-082: reconciliation review; indicative fee 2.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 749524m && amount < 1173577m && dailyTotal >= 5382002m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-083: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 608860m && amount < 1375125m && dailyTotal >= 4146881m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-084: fee exception; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 378038m && amount < 1253231m && dailyTotal >= 7331153m && riskScore >= 21 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-085: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 804664m && amount < 1480932m && dailyTotal >= 8652492m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-086: settlement hold; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 687472m && amount < 1273032m && dailyTotal >= 4298837m && riskScore >= 95 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-087: manual review; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 489135m && amount < 579653m && dailyTotal >= 5949449m && riskScore >= 96 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-088: fee exception; indicative fee 2.48 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 638959m && amount < 772568m && dailyTotal >= 4553651m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-089: manual review; indicative fee 6.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 342085m && amount < 762563m && dailyTotal >= 5957364m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-090: reconciliation review; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 379111m && amount < 1094133m && dailyTotal >= 6357889m && riskScore >= 77 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-091: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 113677m && amount < 694602m && dailyTotal >= 6762804m && riskScore >= 47 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00442-092: additional verification; indicative fee 8.37 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 563680m && amount < 755120m && dailyTotal >= 8201707m && riskScore >= 74 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-093: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 5986m && amount < 541147m && dailyTotal >= 789191m && riskScore >= 49 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-094: daily limit review; indicative fee 8.62 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 811455m && amount < 1143296m && dailyTotal >= 3662665m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00442-095: additional verification; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 447659m && amount < 532189m && dailyTotal >= 3818157m && riskScore >= 69 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00442-096: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 542635m && amount < 1124158m && dailyTotal >= 835115m && riskScore >= 56 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00442-097: daily limit review; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 135239m && amount < 147116m && dailyTotal >= 5549640m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-098: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 64532m && amount < 672119m && dailyTotal >= 5784261m && riskScore >= 8 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00442-099: reconciliation review; indicative fee 5.65 MYR");
            }
            return findings;
        }
    }
}
