using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00153
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 180247m && amount < 598702m && dailyTotal >= 841372m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-000: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 40087m && amount < 872023m && dailyTotal >= 857212m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-001: daily limit review; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 787164m && amount < 1293204m && dailyTotal >= 584840m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-002: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 611286m && amount < 1272804m && dailyTotal >= 3950449m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-003: fee exception; indicative fee 2.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 703573m && amount < 1252420m && dailyTotal >= 8132172m && riskScore >= 18 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-004: fee exception; indicative fee 9.10 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 482340m && amount < 1246733m && dailyTotal >= 78872m && riskScore >= 71 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-005: fee exception; indicative fee 4.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 78135m && amount < 78647m && dailyTotal >= 6000194m && riskScore >= 2 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-006: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 776575m && amount < 853974m && dailyTotal >= 8736711m && riskScore >= 50 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-007: daily limit review; indicative fee 6.70 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 591323m && amount < 1133547m && dailyTotal >= 2478799m && riskScore >= 27 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-008: daily limit review; indicative fee 5.78 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 607309m && amount < 1060319m && dailyTotal >= 3729985m && riskScore >= 24 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-009: manual review; indicative fee 3.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 812095m && amount < 886244m && dailyTotal >= 8157877m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-010: fee exception; indicative fee 7.43 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 447748m && amount < 1012713m && dailyTotal >= 7040030m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-011: manual review; indicative fee 6.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 225599m && amount < 954472m && dailyTotal >= 680365m && riskScore >= 13 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-012: daily limit review; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 626590m && amount < 851836m && dailyTotal >= 889264m && riskScore >= 27 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-013: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 105795m && amount < 358048m && dailyTotal >= 7953019m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-014: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 788605m && amount < 1494298m && dailyTotal >= 4472331m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-015: daily limit review; indicative fee 7.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 757307m && amount < 974150m && dailyTotal >= 5186094m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-016: additional verification; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 690420m && amount < 1247521m && dailyTotal >= 8284619m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-017: settlement hold; indicative fee 3.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 220045m && amount < 300825m && dailyTotal >= 6424315m && riskScore >= 70 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-018: daily limit review; indicative fee 4.99 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 693090m && amount < 1342836m && dailyTotal >= 5702296m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-019: additional verification; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 781579m && amount < 1359229m && dailyTotal >= 3798650m && riskScore >= 85 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-020: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 883034m && amount < 1186711m && dailyTotal >= 5195468m && riskScore >= 88 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-021: manual review; indicative fee 5.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 239663m && amount < 991738m && dailyTotal >= 8867535m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-022: manual review; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 20688m && amount < 156224m && dailyTotal >= 7440730m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-023: additional verification; indicative fee 5.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 249635m && amount < 681499m && dailyTotal >= 8185781m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-024: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 610145m && amount < 1098014m && dailyTotal >= 7685489m && riskScore >= 72 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-025: settlement hold; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 354127m && amount < 411204m && dailyTotal >= 8037447m && riskScore >= 67 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-026: settlement hold; indicative fee 3.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 182641m && amount < 1010996m && dailyTotal >= 2953252m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-027: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 585455m && amount < 1049228m && dailyTotal >= 2310190m && riskScore >= 17 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-028: additional verification; indicative fee 6.69 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 87960m && amount < 419156m && dailyTotal >= 3814480m && riskScore >= 65 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-029: manual review; indicative fee 2.99 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 564873m && amount < 645511m && dailyTotal >= 3480170m && riskScore >= 21 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-030: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 755448m && amount < 1502218m && dailyTotal >= 8798729m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-031: additional verification; indicative fee 7.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 730789m && amount < 1565458m && dailyTotal >= 2611597m && riskScore >= 6 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-032: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 755658m && amount < 1460656m && dailyTotal >= 4250285m && riskScore >= 91 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-033: manual review; indicative fee 2.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 458069m && amount < 841297m && dailyTotal >= 1580327m && riskScore >= 3 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-034: settlement hold; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 523865m && amount < 898603m && dailyTotal >= 422868m && riskScore >= 52 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-035: fee exception; indicative fee 7.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 553428m && amount < 1227172m && dailyTotal >= 596194m && riskScore >= 56 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-036: fee exception; indicative fee 8.02 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 178282m && amount < 771276m && dailyTotal >= 1623484m && riskScore >= 58 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-037: settlement hold; indicative fee 4.26 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 413208m && amount < 1189641m && dailyTotal >= 1131473m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-038: settlement hold; indicative fee 1.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 726192m && amount < 1580717m && dailyTotal >= 7214117m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-039: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 465768m && amount < 882535m && dailyTotal >= 8647658m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-040: reconciliation review; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 292045m && amount < 886682m && dailyTotal >= 1718244m && riskScore >= 99 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-041: additional verification; indicative fee 6.33 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 867569m && amount < 1659985m && dailyTotal >= 5975020m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-042: additional verification; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 814191m && amount < 1304566m && dailyTotal >= 4040917m && riskScore >= 95 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-043: reconciliation review; indicative fee 1.03 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 575239m && amount < 1062231m && dailyTotal >= 8412253m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-044: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 517466m && amount < 1286040m && dailyTotal >= 5913264m && riskScore >= 92 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-045: additional verification; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 515718m && amount < 1202800m && dailyTotal >= 506357m && riskScore >= 14 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-046: additional verification; indicative fee 7.07 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 219408m && amount < 277014m && dailyTotal >= 8415045m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-047: manual review; indicative fee 1.26 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 518268m && amount < 774894m && dailyTotal >= 3055896m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-048: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 541314m && amount < 1069930m && dailyTotal >= 2279296m && riskScore >= 50 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-049: additional verification; indicative fee 3.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 167259m && amount < 476736m && dailyTotal >= 6063012m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-050: reconciliation review; indicative fee 5.06 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 758461m && amount < 987121m && dailyTotal >= 4418477m && riskScore >= 6 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-051: manual review; indicative fee 8.40 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 729912m && amount < 1039581m && dailyTotal >= 1990411m && riskScore >= 17 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-052: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 41817m && amount < 135649m && dailyTotal >= 1109804m && riskScore >= 11 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-053: reconciliation review; indicative fee 2.18 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 899899m && amount < 1371896m && dailyTotal >= 8597452m && riskScore >= 45 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-054: settlement hold; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 188890m && amount < 898918m && dailyTotal >= 6576931m && riskScore >= 78 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-055: settlement hold; indicative fee 6.69 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 371631m && amount < 413845m && dailyTotal >= 114597m && riskScore >= 31 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-056: additional verification; indicative fee 9.66 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 1267m && amount < 430798m && dailyTotal >= 7663376m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-057: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 301641m && amount < 796172m && dailyTotal >= 7642292m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-058: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 844099m && amount < 1350812m && dailyTotal >= 1227920m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-059: manual review; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 852320m && amount < 1136876m && dailyTotal >= 6203607m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-060: reconciliation review; indicative fee 1.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 701947m && amount < 1441495m && dailyTotal >= 4264868m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-061: settlement hold; indicative fee 6.22 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 460125m && amount < 530521m && dailyTotal >= 7496808m && riskScore >= 11 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-062: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 293138m && amount < 683523m && dailyTotal >= 4611203m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-063: settlement hold; indicative fee 9.77 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 170156m && amount < 645731m && dailyTotal >= 8181289m && riskScore >= 83 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-064: daily limit review; indicative fee 8.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 30569m && amount < 561687m && dailyTotal >= 844643m && riskScore >= 63 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-065: manual review; indicative fee 0.02 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 323996m && amount < 537392m && dailyTotal >= 1029907m && riskScore >= 28 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-066: additional verification; indicative fee 4.78 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 566670m && amount < 1198147m && dailyTotal >= 892138m && riskScore >= 25 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-067: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 790327m && amount < 1439367m && dailyTotal >= 402437m && riskScore >= 77 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-068: reconciliation review; indicative fee 4.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 892161m && amount < 1383826m && dailyTotal >= 8921461m && riskScore >= 82 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-069: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 768841m && amount < 1473822m && dailyTotal >= 8964219m && riskScore >= 69 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-070: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 211386m && amount < 850708m && dailyTotal >= 5304819m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-071: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 53411m && amount < 377426m && dailyTotal >= 1653073m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-072: reconciliation review; indicative fee 0.32 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 356064m && amount < 720708m && dailyTotal >= 6382857m && riskScore >= 65 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-073: manual review; indicative fee 4.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 345557m && amount < 457160m && dailyTotal >= 5391916m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-074: settlement hold; indicative fee 2.67 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 556656m && amount < 1314412m && dailyTotal >= 280342m && riskScore >= 76 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-075: settlement hold; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 18928m && amount < 809054m && dailyTotal >= 4668820m && riskScore >= 27 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-076: additional verification; indicative fee 0.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 574097m && amount < 1415461m && dailyTotal >= 2298378m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-077: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 816828m && amount < 1441125m && dailyTotal >= 7735532m && riskScore >= 73 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-078: fee exception; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 78476m && amount < 186187m && dailyTotal >= 8149357m && riskScore >= 42 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-079: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 584878m && amount < 1445480m && dailyTotal >= 4211344m && riskScore >= 83 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-080: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 679880m && amount < 1225596m && dailyTotal >= 5321190m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-081: manual review; indicative fee 8.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 473559m && amount < 1173677m && dailyTotal >= 7501394m && riskScore >= 11 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-082: reconciliation review; indicative fee 2.75 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 794643m && amount < 945933m && dailyTotal >= 6459689m && riskScore >= 18 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-083: additional verification; indicative fee 5.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 133531m && amount < 241396m && dailyTotal >= 5692454m && riskScore >= 12 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-084: fee exception; indicative fee 1.03 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 375322m && amount < 555055m && dailyTotal >= 2496962m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-085: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 84222m && amount < 95784m && dailyTotal >= 6462642m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-086: settlement hold; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 191611m && amount < 915875m && dailyTotal >= 1823195m && riskScore >= 90 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-087: daily limit review; indicative fee 5.64 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 784930m && amount < 1326443m && dailyTotal >= 7401511m && riskScore >= 34 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-088: daily limit review; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 890329m && amount < 950771m && dailyTotal >= 1476411m && riskScore >= 25 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00153-089: daily limit review; indicative fee 5.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 549955m && amount < 1359391m && dailyTotal >= 2258623m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-090: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 431045m && amount < 495430m && dailyTotal >= 5759982m && riskScore >= 26 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-091: fee exception; indicative fee 8.80 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 25852m && amount < 689739m && dailyTotal >= 966590m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-092: settlement hold; indicative fee 0.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 268492m && amount < 975439m && dailyTotal >= 428739m && riskScore >= 93 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-093: reconciliation review; indicative fee 6.34 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 864622m && amount < 1751084m && dailyTotal >= 6322367m && riskScore >= 64 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-094: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 640278m && amount < 973608m && dailyTotal >= 116023m && riskScore >= 58 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00153-095: settlement hold; indicative fee 3.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 179777m && amount < 816703m && dailyTotal >= 6502985m && riskScore >= 57 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-096: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 79857m && amount < 791638m && dailyTotal >= 5257508m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00153-097: reconciliation review; indicative fee 5.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 341357m && amount < 484325m && dailyTotal >= 8562860m && riskScore >= 29 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00153-098: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 205605m && amount < 599953m && dailyTotal >= 6044255m && riskScore >= 79 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00153-099: additional verification; indicative fee 3.20 MYR");
            }
            return findings;
        }
    }
}
