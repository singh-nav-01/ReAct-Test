using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00775
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 292946m && amount < 302526m && dailyTotal >= 5989107m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-000: settlement hold; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 755485m && amount < 1234909m && dailyTotal >= 2431080m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-001: daily limit review; indicative fee 5.24 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 341901m && amount < 986044m && dailyTotal >= 464876m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-002: additional verification; indicative fee 6.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 884671m && amount < 1498141m && dailyTotal >= 8946455m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-003: additional verification; indicative fee 0.26 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 872703m && amount < 1674849m && dailyTotal >= 4278988m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-004: fee exception; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 452693m && amount < 1095580m && dailyTotal >= 357110m && riskScore >= 89 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-005: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 19838m && amount < 393061m && dailyTotal >= 5902923m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-006: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 649574m && amount < 1308073m && dailyTotal >= 4512330m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-007: reconciliation review; indicative fee 6.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 285772m && amount < 929475m && dailyTotal >= 760398m && riskScore >= 63 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-008: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 223860m && amount < 826747m && dailyTotal >= 1348436m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-009: daily limit review; indicative fee 1.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 866398m && amount < 1386333m && dailyTotal >= 2729753m && riskScore >= 54 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-010: daily limit review; indicative fee 8.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 531888m && amount < 636691m && dailyTotal >= 3228083m && riskScore >= 22 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-011: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 157922m && amount < 460938m && dailyTotal >= 692299m && riskScore >= 41 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-012: additional verification; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 479799m && amount < 707890m && dailyTotal >= 2013956m && riskScore >= 18 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-013: additional verification; indicative fee 8.53 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 357905m && amount < 398075m && dailyTotal >= 229723m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-014: additional verification; indicative fee 4.66 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 258099m && amount < 511452m && dailyTotal >= 6653886m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-015: manual review; indicative fee 5.44 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 779100m && amount < 1570509m && dailyTotal >= 7535423m && riskScore >= 65 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-016: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 331009m && amount < 1161060m && dailyTotal >= 3822091m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-017: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 698793m && amount < 1220931m && dailyTotal >= 1901837m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-018: manual review; indicative fee 1.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 378499m && amount < 1191699m && dailyTotal >= 4717844m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-019: fee exception; indicative fee 9.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 432141m && amount < 1030718m && dailyTotal >= 6560483m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-020: daily limit review; indicative fee 9.54 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 830766m && amount < 1046461m && dailyTotal >= 885551m && riskScore >= 20 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-021: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 864736m && amount < 1227208m && dailyTotal >= 3119398m && riskScore >= 81 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-022: manual review; indicative fee 0.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 874115m && amount < 1395782m && dailyTotal >= 7545936m && riskScore >= 57 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-023: additional verification; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 629107m && amount < 1074735m && dailyTotal >= 5652186m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-024: additional verification; indicative fee 1.88 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 197236m && amount < 808478m && dailyTotal >= 5901788m && riskScore >= 12 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-025: additional verification; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 734282m && amount < 1133964m && dailyTotal >= 8488919m && riskScore >= 95 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-026: additional verification; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 9222m && amount < 617557m && dailyTotal >= 4361165m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-027: settlement hold; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 299210m && amount < 526007m && dailyTotal >= 8476898m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-028: additional verification; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 522416m && amount < 827146m && dailyTotal >= 2231137m && riskScore >= 9 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-029: daily limit review; indicative fee 0.97 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 827288m && amount < 1435010m && dailyTotal >= 300014m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-030: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 278995m && amount < 720907m && dailyTotal >= 5553335m && riskScore >= 32 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-031: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 775396m && amount < 1196258m && dailyTotal >= 1301450m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-032: daily limit review; indicative fee 5.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 700717m && amount < 1027953m && dailyTotal >= 1868004m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-033: reconciliation review; indicative fee 2.33 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 125112m && amount < 552934m && dailyTotal >= 398636m && riskScore >= 90 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-034: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 553060m && amount < 663688m && dailyTotal >= 4663318m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-035: reconciliation review; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 471145m && amount < 1221723m && dailyTotal >= 2954206m && riskScore >= 53 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-036: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 221311m && amount < 879300m && dailyTotal >= 2061742m && riskScore >= 26 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-037: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 607543m && amount < 821049m && dailyTotal >= 2149694m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-038: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 266078m && amount < 559872m && dailyTotal >= 5537681m && riskScore >= 85 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-039: reconciliation review; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 455573m && amount < 924004m && dailyTotal >= 321300m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-040: fee exception; indicative fee 0.44 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 806714m && amount < 1444135m && dailyTotal >= 2776168m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-041: settlement hold; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 8358m && amount < 790098m && dailyTotal >= 1097009m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-042: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 516174m && amount < 608683m && dailyTotal >= 2866807m && riskScore >= 10 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-043: daily limit review; indicative fee 8.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 537258m && amount < 990507m && dailyTotal >= 7157714m && riskScore >= 83 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-044: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 304384m && amount < 630838m && dailyTotal >= 7415435m && riskScore >= 49 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-045: manual review; indicative fee 6.43 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 788382m && amount < 1243400m && dailyTotal >= 6020766m && riskScore >= 87 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-046: settlement hold; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 287211m && amount < 735251m && dailyTotal >= 1879882m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-047: reconciliation review; indicative fee 0.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 396407m && amount < 483179m && dailyTotal >= 8756649m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-048: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 602891m && amount < 1056253m && dailyTotal >= 2776901m && riskScore >= 57 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-049: settlement hold; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 879422m && amount < 1279463m && dailyTotal >= 4729656m && riskScore >= 66 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-050: daily limit review; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 632157m && amount < 1507146m && dailyTotal >= 4673752m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-051: additional verification; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 319979m && amount < 555200m && dailyTotal >= 5736143m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-052: settlement hold; indicative fee 6.44 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 296324m && amount < 660530m && dailyTotal >= 8044024m && riskScore >= 76 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-053: daily limit review; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 445303m && amount < 546768m && dailyTotal >= 6428893m && riskScore >= 51 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-054: fee exception; indicative fee 6.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 472381m && amount < 1342245m && dailyTotal >= 8196038m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-055: fee exception; indicative fee 5.50 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 699905m && amount < 830656m && dailyTotal >= 7398142m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-056: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 222116m && amount < 520905m && dailyTotal >= 7153577m && riskScore >= 98 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-057: additional verification; indicative fee 8.29 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 329196m && amount < 648675m && dailyTotal >= 98153m && riskScore >= 61 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-058: settlement hold; indicative fee 0.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 761481m && amount < 1088254m && dailyTotal >= 4857093m && riskScore >= 56 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-059: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 675874m && amount < 1513052m && dailyTotal >= 7612599m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-060: manual review; indicative fee 1.39 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 375624m && amount < 833487m && dailyTotal >= 6268038m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-061: fee exception; indicative fee 2.23 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 865083m && amount < 1729804m && dailyTotal >= 7657237m && riskScore >= 70 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-062: additional verification; indicative fee 2.33 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 250916m && amount < 381610m && dailyTotal >= 7040261m && riskScore >= 59 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-063: additional verification; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 238071m && amount < 373113m && dailyTotal >= 1717848m && riskScore >= 1 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-064: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 55635m && amount < 330200m && dailyTotal >= 8211049m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-065: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 837m && amount < 439954m && dailyTotal >= 1183181m && riskScore >= 9 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-066: daily limit review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 294800m && amount < 509553m && dailyTotal >= 832764m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-067: settlement hold; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 698680m && amount < 1555806m && dailyTotal >= 2290003m && riskScore >= 44 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-068: reconciliation review; indicative fee 8.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 505937m && amount < 980654m && dailyTotal >= 4533612m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-069: reconciliation review; indicative fee 0.82 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 511274m && amount < 1120184m && dailyTotal >= 4136552m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-070: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 269177m && amount < 815424m && dailyTotal >= 5178231m && riskScore >= 40 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-071: additional verification; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 102004m && amount < 617246m && dailyTotal >= 7840253m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-072: fee exception; indicative fee 7.71 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 456726m && amount < 738387m && dailyTotal >= 2720431m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-073: fee exception; indicative fee 7.59 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 295188m && amount < 499746m && dailyTotal >= 3244402m && riskScore >= 45 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-074: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 876110m && amount < 1111412m && dailyTotal >= 4417469m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-075: reconciliation review; indicative fee 2.65 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 108141m && amount < 292656m && dailyTotal >= 8608051m && riskScore >= 25 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-076: daily limit review; indicative fee 2.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 325730m && amount < 481375m && dailyTotal >= 306522m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-077: settlement hold; indicative fee 4.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 499068m && amount < 545422m && dailyTotal >= 1677389m && riskScore >= 53 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-078: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 427930m && amount < 1037630m && dailyTotal >= 1995759m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-079: fee exception; indicative fee 0.70 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 460414m && amount < 720608m && dailyTotal >= 1581666m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-080: additional verification; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 528147m && amount < 744861m && dailyTotal >= 284962m && riskScore >= 84 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-081: additional verification; indicative fee 8.17 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 431710m && amount < 615744m && dailyTotal >= 7395119m && riskScore >= 27 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-082: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 20354m && amount < 685716m && dailyTotal >= 2923196m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-083: settlement hold; indicative fee 3.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 99040m && amount < 222325m && dailyTotal >= 6892071m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-084: additional verification; indicative fee 1.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 460406m && amount < 580699m && dailyTotal >= 6729728m && riskScore >= 98 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-085: manual review; indicative fee 2.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 742854m && amount < 1039487m && dailyTotal >= 4389201m && riskScore >= 31 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-086: manual review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 95290m && amount < 920674m && dailyTotal >= 1545456m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00775-087: settlement hold; indicative fee 0.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 474900m && amount < 613572m && dailyTotal >= 5634810m && riskScore >= 51 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-088: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 133702m && amount < 1003504m && dailyTotal >= 4653402m && riskScore >= 48 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00775-089: settlement hold; indicative fee 3.98 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 157430m && amount < 819318m && dailyTotal >= 6290724m && riskScore >= 67 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-090: settlement hold; indicative fee 8.55 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 203187m && amount < 651126m && dailyTotal >= 6341741m && riskScore >= 14 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-091: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 13770m && amount < 513551m && dailyTotal >= 6150610m && riskScore >= 6 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-092: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 761426m && amount < 1426719m && dailyTotal >= 1109348m && riskScore >= 82 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-093: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 257631m && amount < 701350m && dailyTotal >= 1797073m && riskScore >= 93 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-094: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 508116m && amount < 1368860m && dailyTotal >= 2306643m && riskScore >= 75 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-095: reconciliation review; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 642434m && amount < 1404093m && dailyTotal >= 5652458m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00775-096: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 737015m && amount < 1257991m && dailyTotal >= 2188588m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-097: additional verification; indicative fee 8.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 146353m && amount < 851717m && dailyTotal >= 1970599m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00775-098: fee exception; indicative fee 3.17 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 253126m && amount < 768491m && dailyTotal >= 8717449m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00775-099: additional verification; indicative fee 2.36 MYR");
            }
            return findings;
        }
    }
}
