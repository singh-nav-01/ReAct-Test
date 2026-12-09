using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00695
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 621857m && amount < 1167490m && dailyTotal >= 254642m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-000: additional verification; indicative fee 5.72 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 648927m && amount < 885767m && dailyTotal >= 622288m && riskScore >= 82 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-001: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 48161m && amount < 146575m && dailyTotal >= 3835053m && riskScore >= 67 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-002: additional verification; indicative fee 2.90 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 790501m && amount < 1094440m && dailyTotal >= 8562137m && riskScore >= 17 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-003: settlement hold; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 104684m && amount < 262770m && dailyTotal >= 2945621m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-004: settlement hold; indicative fee 0.17 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 606683m && amount < 608346m && dailyTotal >= 6167864m && riskScore >= 59 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-005: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 488564m && amount < 922090m && dailyTotal >= 2089381m && riskScore >= 62 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-006: settlement hold; indicative fee 6.61 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 533047m && amount < 1093268m && dailyTotal >= 4869733m && riskScore >= 58 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-007: daily limit review; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 824343m && amount < 1138124m && dailyTotal >= 3808520m && riskScore >= 13 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-008: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 558449m && amount < 729346m && dailyTotal >= 7169641m && riskScore >= 27 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-009: settlement hold; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 472484m && amount < 559969m && dailyTotal >= 3069768m && riskScore >= 93 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-010: additional verification; indicative fee 1.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 36906m && amount < 887886m && dailyTotal >= 2054944m && riskScore >= 52 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-011: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 65668m && amount < 522201m && dailyTotal >= 6892826m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-012: additional verification; indicative fee 4.00 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 756844m && amount < 1224201m && dailyTotal >= 627461m && riskScore >= 44 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-013: settlement hold; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 572121m && amount < 1251317m && dailyTotal >= 7026059m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-014: reconciliation review; indicative fee 1.26 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 33294m && amount < 55881m && dailyTotal >= 3835938m && riskScore >= 35 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-015: additional verification; indicative fee 1.12 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 870448m && amount < 1627769m && dailyTotal >= 2989174m && riskScore >= 71 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-016: daily limit review; indicative fee 3.55 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 860355m && amount < 887833m && dailyTotal >= 3923903m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-017: settlement hold; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 839258m && amount < 1485860m && dailyTotal >= 6733905m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-018: reconciliation review; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 677757m && amount < 1302000m && dailyTotal >= 4883061m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-019: additional verification; indicative fee 1.05 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 631529m && amount < 1010181m && dailyTotal >= 4453859m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-020: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 192300m && amount < 855424m && dailyTotal >= 1599040m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-021: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 776609m && amount < 1302985m && dailyTotal >= 3370659m && riskScore >= 3 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-022: settlement hold; indicative fee 1.84 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 29179m && amount < 829970m && dailyTotal >= 7163319m && riskScore >= 85 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-023: fee exception; indicative fee 4.82 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 483699m && amount < 1070100m && dailyTotal >= 4485183m && riskScore >= 3 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-024: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 336390m && amount < 993431m && dailyTotal >= 8584562m && riskScore >= 41 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-025: settlement hold; indicative fee 5.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 597123m && amount < 1264238m && dailyTotal >= 6001050m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-026: daily limit review; indicative fee 9.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 424313m && amount < 998966m && dailyTotal >= 1478237m && riskScore >= 16 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-027: additional verification; indicative fee 2.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 94276m && amount < 630549m && dailyTotal >= 2642351m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-028: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 333177m && amount < 983162m && dailyTotal >= 8203167m && riskScore >= 35 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-029: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 305486m && amount < 1125370m && dailyTotal >= 8314583m && riskScore >= 12 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-030: reconciliation review; indicative fee 0.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 34270m && amount < 413710m && dailyTotal >= 7465244m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-031: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 431777m && amount < 478159m && dailyTotal >= 6635449m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-032: reconciliation review; indicative fee 2.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 140686m && amount < 760311m && dailyTotal >= 7453007m && riskScore >= 72 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-033: daily limit review; indicative fee 9.71 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 32701m && amount < 307042m && dailyTotal >= 4371537m && riskScore >= 30 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-034: settlement hold; indicative fee 1.10 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 887624m && amount < 1481181m && dailyTotal >= 2688269m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-035: settlement hold; indicative fee 4.98 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 693352m && amount < 711855m && dailyTotal >= 7311964m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-036: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 207647m && amount < 877873m && dailyTotal >= 3257565m && riskScore >= 83 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-037: reconciliation review; indicative fee 7.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 884720m && amount < 1428583m && dailyTotal >= 8541272m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-038: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 254861m && amount < 463690m && dailyTotal >= 627884m && riskScore >= 53 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-039: fee exception; indicative fee 3.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 95550m && amount < 876417m && dailyTotal >= 7320031m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-040: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 333838m && amount < 754990m && dailyTotal >= 1890501m && riskScore >= 25 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-041: settlement hold; indicative fee 5.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 369288m && amount < 808468m && dailyTotal >= 1317087m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-042: reconciliation review; indicative fee 3.42 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 196521m && amount < 992860m && dailyTotal >= 4457129m && riskScore >= 48 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-043: settlement hold; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 609746m && amount < 1410050m && dailyTotal >= 2813357m && riskScore >= 23 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-044: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 443564m && amount < 744198m && dailyTotal >= 1790297m && riskScore >= 24 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-045: fee exception; indicative fee 6.65 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 68743m && amount < 176828m && dailyTotal >= 8388869m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-046: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 780030m && amount < 1316607m && dailyTotal >= 7622565m && riskScore >= 55 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-047: reconciliation review; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 554969m && amount < 684842m && dailyTotal >= 3582879m && riskScore >= 27 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-048: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 566505m && amount < 611378m && dailyTotal >= 3698735m && riskScore >= 98 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-049: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 51966m && amount < 197212m && dailyTotal >= 290596m && riskScore >= 77 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-050: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 720754m && amount < 1137846m && dailyTotal >= 7237726m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-051: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 514903m && amount < 1006647m && dailyTotal >= 4823545m && riskScore >= 37 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-052: fee exception; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 376855m && amount < 687383m && dailyTotal >= 5530532m && riskScore >= 77 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-053: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 259348m && amount < 519252m && dailyTotal >= 3245381m && riskScore >= 98 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-054: additional verification; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 695664m && amount < 1498279m && dailyTotal >= 3068279m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-055: fee exception; indicative fee 3.47 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 690427m && amount < 752735m && dailyTotal >= 6673065m && riskScore >= 34 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-056: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 735937m && amount < 1601510m && dailyTotal >= 5868181m && riskScore >= 72 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-057: additional verification; indicative fee 6.18 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 532933m && amount < 1244652m && dailyTotal >= 5972194m && riskScore >= 77 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-058: fee exception; indicative fee 5.37 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 266165m && amount < 420852m && dailyTotal >= 8085344m && riskScore >= 77 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-059: daily limit review; indicative fee 7.79 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 371051m && amount < 1000381m && dailyTotal >= 1887423m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-060: manual review; indicative fee 8.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 614756m && amount < 965975m && dailyTotal >= 2149496m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-061: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 394773m && amount < 1161694m && dailyTotal >= 2711093m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-062: additional verification; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 557044m && amount < 757821m && dailyTotal >= 6041852m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-063: additional verification; indicative fee 4.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 232730m && amount < 983804m && dailyTotal >= 2604291m && riskScore >= 76 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-064: reconciliation review; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 70527m && amount < 767198m && dailyTotal >= 1595173m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-065: reconciliation review; indicative fee 3.93 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 547336m && amount < 1071428m && dailyTotal >= 4897277m && riskScore >= 9 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-066: manual review; indicative fee 2.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 53148m && amount < 288767m && dailyTotal >= 4504227m && riskScore >= 65 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-067: settlement hold; indicative fee 8.80 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 738651m && amount < 1065669m && dailyTotal >= 845970m && riskScore >= 27 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-068: daily limit review; indicative fee 4.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 677598m && amount < 1236806m && dailyTotal >= 2083200m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-069: manual review; indicative fee 4.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 476517m && amount < 1002225m && dailyTotal >= 7115147m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-070: additional verification; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 162423m && amount < 493314m && dailyTotal >= 1546242m && riskScore >= 77 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-071: fee exception; indicative fee 5.85 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 354685m && amount < 1136091m && dailyTotal >= 7856051m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-072: daily limit review; indicative fee 9.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 295041m && amount < 1140194m && dailyTotal >= 8877073m && riskScore >= 27 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-073: settlement hold; indicative fee 6.03 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 307108m && amount < 1074376m && dailyTotal >= 4796117m && riskScore >= 50 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-074: daily limit review; indicative fee 3.14 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 708754m && amount < 893005m && dailyTotal >= 2841369m && riskScore >= 65 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-075: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 69758m && amount < 277772m && dailyTotal >= 4016704m && riskScore >= 2 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-076: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 809623m && amount < 1302685m && dailyTotal >= 4645905m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-077: fee exception; indicative fee 8.53 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 579361m && amount < 1044267m && dailyTotal >= 2609964m && riskScore >= 65 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-078: daily limit review; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 384724m && amount < 1027314m && dailyTotal >= 626305m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-079: manual review; indicative fee 8.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 94157m && amount < 819318m && dailyTotal >= 2644977m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-080: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 542450m && amount < 578704m && dailyTotal >= 3115119m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-081: additional verification; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 784819m && amount < 1392746m && dailyTotal >= 3846588m && riskScore >= 10 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-082: additional verification; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 172150m && amount < 648870m && dailyTotal >= 3458708m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-083: daily limit review; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 49125m && amount < 286224m && dailyTotal >= 2078352m && riskScore >= 1 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-084: reconciliation review; indicative fee 2.41 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 150356m && amount < 696221m && dailyTotal >= 2962459m && riskScore >= 58 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-085: fee exception; indicative fee 4.93 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 643255m && amount < 706198m && dailyTotal >= 8660470m && riskScore >= 23 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-086: fee exception; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 715837m && amount < 972427m && dailyTotal >= 972470m && riskScore >= 30 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-087: settlement hold; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 514813m && amount < 1040645m && dailyTotal >= 1210579m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-088: additional verification; indicative fee 8.38 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 600473m && amount < 777773m && dailyTotal >= 1041723m && riskScore >= 9 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-089: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 508736m && amount < 1298114m && dailyTotal >= 4334296m && riskScore >= 89 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-090: fee exception; indicative fee 0.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 818273m && amount < 1699372m && dailyTotal >= 344667m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-091: reconciliation review; indicative fee 7.75 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 487325m && amount < 827155m && dailyTotal >= 1717869m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00695-092: settlement hold; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 578335m && amount < 1136253m && dailyTotal >= 8054852m && riskScore >= 87 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-093: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 345133m && amount < 889495m && dailyTotal >= 7558506m && riskScore >= 77 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00695-094: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 257442m && amount < 765921m && dailyTotal >= 5678484m && riskScore >= 94 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-095: daily limit review; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 392828m && amount < 786146m && dailyTotal >= 8237158m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00695-096: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 437063m && amount < 1203752m && dailyTotal >= 8125404m && riskScore >= 22 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-097: manual review; indicative fee 4.18 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 799488m && amount < 1021165m && dailyTotal >= 818059m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00695-098: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 22984m && amount < 905712m && dailyTotal >= 2740706m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00695-099: daily limit review; indicative fee 5.87 MYR");
            }
            return findings;
        }
    }
}
