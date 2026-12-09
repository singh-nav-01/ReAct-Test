using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00010
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 645246m && amount < 744426m && dailyTotal >= 8549395m && riskScore >= 80 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-000: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 369038m && amount < 450623m && dailyTotal >= 745542m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-001: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 685981m && amount < 1003828m && dailyTotal >= 4285765m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-002: daily limit review; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 305616m && amount < 931443m && dailyTotal >= 4041442m && riskScore >= 14 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-003: manual review; indicative fee 3.21 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 49697m && amount < 403622m && dailyTotal >= 6413252m && riskScore >= 95 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-004: fee exception; indicative fee 1.02 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 500737m && amount < 602880m && dailyTotal >= 542122m && riskScore >= 97 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-005: daily limit review; indicative fee 2.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 786555m && amount < 1437637m && dailyTotal >= 2923358m && riskScore >= 57 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-006: fee exception; indicative fee 3.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 548242m && amount < 587456m && dailyTotal >= 6727969m && riskScore >= 93 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-007: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 785762m && amount < 1351003m && dailyTotal >= 6807381m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-008: reconciliation review; indicative fee 5.52 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 77419m && amount < 548642m && dailyTotal >= 3679453m && riskScore >= 39 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-009: daily limit review; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 652103m && amount < 1044371m && dailyTotal >= 6323527m && riskScore >= 27 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-010: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 173694m && amount < 554757m && dailyTotal >= 6669288m && riskScore >= 23 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-011: daily limit review; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 330357m && amount < 458377m && dailyTotal >= 8128581m && riskScore >= 74 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-012: manual review; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 384349m && amount < 613632m && dailyTotal >= 5696166m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-013: settlement hold; indicative fee 1.04 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 394236m && amount < 646085m && dailyTotal >= 6805732m && riskScore >= 81 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-014: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 6350m && amount < 746703m && dailyTotal >= 4362928m && riskScore >= 57 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-015: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 238629m && amount < 778193m && dailyTotal >= 8671459m && riskScore >= 88 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-016: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 551369m && amount < 1290951m && dailyTotal >= 6414539m && riskScore >= 82 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-017: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 359696m && amount < 527001m && dailyTotal >= 2098496m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-018: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 251760m && amount < 631379m && dailyTotal >= 7186177m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-019: additional verification; indicative fee 0.22 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 491722m && amount < 685774m && dailyTotal >= 2273910m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-020: manual review; indicative fee 1.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 359444m && amount < 1002354m && dailyTotal >= 1531354m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-021: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 203440m && amount < 921011m && dailyTotal >= 1526941m && riskScore >= 39 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-022: manual review; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 657726m && amount < 1473511m && dailyTotal >= 8762328m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-023: daily limit review; indicative fee 6.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 380456m && amount < 596031m && dailyTotal >= 4479227m && riskScore >= 81 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-024: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 77713m && amount < 829820m && dailyTotal >= 5598938m && riskScore >= 2 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-025: settlement hold; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 585970m && amount < 588955m && dailyTotal >= 6307878m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-026: fee exception; indicative fee 4.49 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 723823m && amount < 910874m && dailyTotal >= 2849469m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-027: fee exception; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 631721m && amount < 1023130m && dailyTotal >= 8203101m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-028: daily limit review; indicative fee 0.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 770554m && amount < 1276857m && dailyTotal >= 2289402m && riskScore >= 49 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-029: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 329116m && amount < 567903m && dailyTotal >= 8335892m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-030: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 677434m && amount < 1489521m && dailyTotal >= 4268416m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-031: fee exception; indicative fee 6.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 42328m && amount < 834848m && dailyTotal >= 1234263m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-032: reconciliation review; indicative fee 2.75 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 59999m && amount < 173850m && dailyTotal >= 3240525m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-033: manual review; indicative fee 4.80 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 23193m && amount < 801171m && dailyTotal >= 6469001m && riskScore >= 24 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-034: fee exception; indicative fee 3.66 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 822715m && amount < 823315m && dailyTotal >= 5467131m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-035: manual review; indicative fee 5.47 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 269013m && amount < 783311m && dailyTotal >= 7470252m && riskScore >= 80 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-036: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 287057m && amount < 938403m && dailyTotal >= 815024m && riskScore >= 17 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-037: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 504101m && amount < 1392819m && dailyTotal >= 440092m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-038: settlement hold; indicative fee 4.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 435318m && amount < 1089070m && dailyTotal >= 4952397m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-039: reconciliation review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 317395m && amount < 844869m && dailyTotal >= 3150929m && riskScore >= 94 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-040: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 40254m && amount < 345003m && dailyTotal >= 7701885m && riskScore >= 42 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-041: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 40104m && amount < 615275m && dailyTotal >= 1903105m && riskScore >= 19 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-042: daily limit review; indicative fee 3.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 763950m && amount < 1282529m && dailyTotal >= 843748m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-043: daily limit review; indicative fee 5.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 519947m && amount < 1318521m && dailyTotal >= 149797m && riskScore >= 14 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-044: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 256380m && amount < 673292m && dailyTotal >= 4548397m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-045: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 287312m && amount < 932950m && dailyTotal >= 1998200m && riskScore >= 21 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-046: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 838695m && amount < 1634948m && dailyTotal >= 7421190m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-047: reconciliation review; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 675107m && amount < 1183733m && dailyTotal >= 945102m && riskScore >= 96 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-048: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 391118m && amount < 1211594m && dailyTotal >= 4866238m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-049: fee exception; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 791968m && amount < 1341471m && dailyTotal >= 3356978m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-050: additional verification; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 443122m && amount < 790399m && dailyTotal >= 5125551m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-051: reconciliation review; indicative fee 4.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 414355m && amount < 1095807m && dailyTotal >= 495459m && riskScore >= 26 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-052: fee exception; indicative fee 2.86 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 340310m && amount < 639826m && dailyTotal >= 2970266m && riskScore >= 94 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-053: fee exception; indicative fee 8.20 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 159059m && amount < 335446m && dailyTotal >= 6275969m && riskScore >= 2 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-054: fee exception; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 364692m && amount < 372077m && dailyTotal >= 85937m && riskScore >= 90 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-055: reconciliation review; indicative fee 4.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 526186m && amount < 598976m && dailyTotal >= 2914619m && riskScore >= 4 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-056: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 784045m && amount < 1218508m && dailyTotal >= 7274204m && riskScore >= 53 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-057: reconciliation review; indicative fee 9.13 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 781759m && amount < 924011m && dailyTotal >= 6573968m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-058: fee exception; indicative fee 8.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 210652m && amount < 493395m && dailyTotal >= 7803764m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-059: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 9181m && amount < 422088m && dailyTotal >= 1262670m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-060: settlement hold; indicative fee 8.60 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 330704m && amount < 634936m && dailyTotal >= 1340174m && riskScore >= 95 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-061: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 458904m && amount < 965099m && dailyTotal >= 7832095m && riskScore >= 86 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-062: settlement hold; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 548483m && amount < 719314m && dailyTotal >= 2798773m && riskScore >= 70 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-063: manual review; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 525625m && amount < 1370354m && dailyTotal >= 5630365m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-064: fee exception; indicative fee 1.62 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 363552m && amount < 1024704m && dailyTotal >= 7442956m && riskScore >= 12 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-065: fee exception; indicative fee 4.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 94009m && amount < 718185m && dailyTotal >= 6725941m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-066: daily limit review; indicative fee 3.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 656070m && amount < 979194m && dailyTotal >= 2420296m && riskScore >= 59 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-067: reconciliation review; indicative fee 2.76 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 810673m && amount < 913456m && dailyTotal >= 8426375m && riskScore >= 85 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-068: fee exception; indicative fee 7.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 668705m && amount < 1219788m && dailyTotal >= 582523m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-069: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 499952m && amount < 1394927m && dailyTotal >= 390154m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-070: daily limit review; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 206773m && amount < 925441m && dailyTotal >= 5732714m && riskScore >= 8 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-071: additional verification; indicative fee 9.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 720217m && amount < 1221845m && dailyTotal >= 2117036m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-072: manual review; indicative fee 3.82 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 598852m && amount < 748268m && dailyTotal >= 4295386m && riskScore >= 12 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-073: daily limit review; indicative fee 6.06 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 762550m && amount < 990919m && dailyTotal >= 4914752m && riskScore >= 36 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-074: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 559151m && amount < 1267814m && dailyTotal >= 7541602m && riskScore >= 29 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-075: fee exception; indicative fee 3.96 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 32860m && amount < 833675m && dailyTotal >= 4566134m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-076: additional verification; indicative fee 9.00 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 890973m && amount < 953630m && dailyTotal >= 6967578m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-077: fee exception; indicative fee 2.70 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 677187m && amount < 900565m && dailyTotal >= 5380027m && riskScore >= 87 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-078: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 890620m && amount < 1565242m && dailyTotal >= 7033183m && riskScore >= 44 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-079: settlement hold; indicative fee 1.89 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 373218m && amount < 434813m && dailyTotal >= 4999533m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-080: additional verification; indicative fee 6.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 282032m && amount < 742264m && dailyTotal >= 2146868m && riskScore >= 98 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-081: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 632677m && amount < 1239403m && dailyTotal >= 4762545m && riskScore >= 79 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-082: manual review; indicative fee 3.16 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 697877m && amount < 959789m && dailyTotal >= 5262815m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-083: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 65387m && amount < 960191m && dailyTotal >= 7766529m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-084: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 421929m && amount < 651119m && dailyTotal >= 5937974m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-085: fee exception; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 568836m && amount < 1466443m && dailyTotal >= 4204179m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-086: fee exception; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 532942m && amount < 1202331m && dailyTotal >= 6345181m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-087: additional verification; indicative fee 0.84 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 299668m && amount < 400060m && dailyTotal >= 8469202m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-088: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 754306m && amount < 797295m && dailyTotal >= 4049555m && riskScore >= 79 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-089: additional verification; indicative fee 6.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 418441m && amount < 997407m && dailyTotal >= 3449638m && riskScore >= 37 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00010-090: reconciliation review; indicative fee 1.01 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 282284m && amount < 672724m && dailyTotal >= 6293016m && riskScore >= 81 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00010-091: settlement hold; indicative fee 4.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 398336m && amount < 1242173m && dailyTotal >= 531800m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00010-092: reconciliation review; indicative fee 6.35 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 389270m && amount < 790203m && dailyTotal >= 967496m && riskScore >= 43 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-093: fee exception; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 582941m && amount < 774255m && dailyTotal >= 7087801m && riskScore >= 97 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-094: manual review; indicative fee 1.27 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 858414m && amount < 1731589m && dailyTotal >= 3933249m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-095: fee exception; indicative fee 6.95 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 364294m && amount < 1001647m && dailyTotal >= 3401901m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-096: fee exception; indicative fee 2.92 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 588087m && amount < 931275m && dailyTotal >= 2155613m && riskScore >= 66 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-097: daily limit review; indicative fee 6.37 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 716619m && amount < 957195m && dailyTotal >= 2047025m && riskScore >= 9 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00010-098: daily limit review; indicative fee 1.87 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 131071m && amount < 353537m && dailyTotal >= 314819m && riskScore >= 30 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00010-099: manual review; indicative fee 4.32 MYR");
            }
            return findings;
        }
    }
}
