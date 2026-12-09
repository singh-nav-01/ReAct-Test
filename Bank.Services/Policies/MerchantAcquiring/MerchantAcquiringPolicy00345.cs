using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00345
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 731987m && amount < 753623m && dailyTotal >= 5592639m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-000: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 71395m && amount < 597186m && dailyTotal >= 5278857m && riskScore >= 6 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-001: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 424830m && amount < 514821m && dailyTotal >= 2756872m && riskScore >= 86 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-002: manual review; indicative fee 5.95 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 52370m && amount < 228374m && dailyTotal >= 328213m && riskScore >= 63 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-003: settlement hold; indicative fee 3.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 840572m && amount < 1323041m && dailyTotal >= 3146162m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-004: additional verification; indicative fee 4.23 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 584809m && amount < 730528m && dailyTotal >= 7494549m && riskScore >= 22 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-005: settlement hold; indicative fee 6.26 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 532366m && amount < 824892m && dailyTotal >= 281849m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-006: manual review; indicative fee 0.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 81814m && amount < 947234m && dailyTotal >= 2462202m && riskScore >= 46 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-007: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 403353m && amount < 778881m && dailyTotal >= 6508248m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-008: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 585498m && amount < 688912m && dailyTotal >= 2778501m && riskScore >= 48 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-009: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 786666m && amount < 1652141m && dailyTotal >= 7532262m && riskScore >= 22 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-010: settlement hold; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 737606m && amount < 1190841m && dailyTotal >= 5313497m && riskScore >= 84 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-011: manual review; indicative fee 9.96 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 632304m && amount < 1360301m && dailyTotal >= 5175995m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-012: manual review; indicative fee 8.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 604750m && amount < 692840m && dailyTotal >= 309004m && riskScore >= 39 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-013: settlement hold; indicative fee 8.14 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 816739m && amount < 949726m && dailyTotal >= 2862305m && riskScore >= 38 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-014: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 798359m && amount < 1690779m && dailyTotal >= 4512277m && riskScore >= 85 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-015: daily limit review; indicative fee 1.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 163274m && amount < 596262m && dailyTotal >= 5493861m && riskScore >= 94 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-016: fee exception; indicative fee 3.70 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 293175m && amount < 857566m && dailyTotal >= 6033468m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-017: daily limit review; indicative fee 2.24 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 778385m && amount < 892233m && dailyTotal >= 6971243m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-018: fee exception; indicative fee 7.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 517494m && amount < 676120m && dailyTotal >= 2555421m && riskScore >= 29 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-019: daily limit review; indicative fee 0.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 42503m && amount < 308293m && dailyTotal >= 7577629m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-020: fee exception; indicative fee 6.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 685856m && amount < 1511821m && dailyTotal >= 1973394m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-021: reconciliation review; indicative fee 8.38 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 354546m && amount < 1035493m && dailyTotal >= 8727213m && riskScore >= 37 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-022: additional verification; indicative fee 5.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 21876m && amount < 333264m && dailyTotal >= 2328217m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-023: settlement hold; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 385888m && amount < 850490m && dailyTotal >= 5551820m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-024: manual review; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 534771m && amount < 847254m && dailyTotal >= 7048467m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-025: reconciliation review; indicative fee 3.04 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 401010m && amount < 729252m && dailyTotal >= 2008770m && riskScore >= 11 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-026: settlement hold; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 703050m && amount < 1580346m && dailyTotal >= 6558410m && riskScore >= 59 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-027: additional verification; indicative fee 9.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 211125m && amount < 572218m && dailyTotal >= 5458078m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-028: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 515535m && amount < 1255050m && dailyTotal >= 6940999m && riskScore >= 61 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-029: additional verification; indicative fee 3.21 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 314160m && amount < 317237m && dailyTotal >= 7603488m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-030: daily limit review; indicative fee 2.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 19271m && amount < 483786m && dailyTotal >= 8192837m && riskScore >= 84 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-031: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 808376m && amount < 1622342m && dailyTotal >= 5552830m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-032: manual review; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 754390m && amount < 989061m && dailyTotal >= 4322058m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-033: settlement hold; indicative fee 7.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 404042m && amount < 435084m && dailyTotal >= 1734123m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-034: settlement hold; indicative fee 6.68 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 493360m && amount < 744452m && dailyTotal >= 4390132m && riskScore >= 11 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-035: fee exception; indicative fee 0.86 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 248690m && amount < 462895m && dailyTotal >= 2753139m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-036: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 49008m && amount < 532146m && dailyTotal >= 5542546m && riskScore >= 78 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-037: manual review; indicative fee 1.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 419209m && amount < 810919m && dailyTotal >= 6419037m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-038: additional verification; indicative fee 7.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 10459m && amount < 63859m && dailyTotal >= 1461727m && riskScore >= 42 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-039: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 709278m && amount < 1411964m && dailyTotal >= 1079586m && riskScore >= 75 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-040: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 149274m && amount < 735541m && dailyTotal >= 5271191m && riskScore >= 56 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-041: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 709368m && amount < 1127452m && dailyTotal >= 8468713m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-042: reconciliation review; indicative fee 0.57 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 662709m && amount < 1324271m && dailyTotal >= 7081534m && riskScore >= 88 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-043: settlement hold; indicative fee 0.19 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 41714m && amount < 245211m && dailyTotal >= 5971721m && riskScore >= 2 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-044: manual review; indicative fee 0.88 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 166336m && amount < 516327m && dailyTotal >= 6842595m && riskScore >= 50 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-045: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 748657m && amount < 779850m && dailyTotal >= 5580545m && riskScore >= 20 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-046: additional verification; indicative fee 9.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 813964m && amount < 924231m && dailyTotal >= 8178907m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-047: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 457508m && amount < 1066433m && dailyTotal >= 4927512m && riskScore >= 10 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-048: reconciliation review; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 63759m && amount < 260924m && dailyTotal >= 5118312m && riskScore >= 15 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-049: settlement hold; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 240666m && amount < 348911m && dailyTotal >= 8846108m && riskScore >= 75 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-050: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 484938m && amount < 958432m && dailyTotal >= 2242308m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-051: daily limit review; indicative fee 7.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 534635m && amount < 1051410m && dailyTotal >= 5396714m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-052: daily limit review; indicative fee 0.51 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 841534m && amount < 1077649m && dailyTotal >= 3301610m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-053: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 552829m && amount < 991962m && dailyTotal >= 1147686m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-054: settlement hold; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 577310m && amount < 1428012m && dailyTotal >= 6164249m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-055: additional verification; indicative fee 0.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 533867m && amount < 584672m && dailyTotal >= 3403643m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-056: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 806005m && amount < 830399m && dailyTotal >= 4258186m && riskScore >= 10 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-057: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 29002m && amount < 56801m && dailyTotal >= 2951038m && riskScore >= 1 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-058: settlement hold; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 316520m && amount < 1042408m && dailyTotal >= 8291086m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-059: fee exception; indicative fee 8.10 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 617576m && amount < 1079846m && dailyTotal >= 7212251m && riskScore >= 57 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-060: manual review; indicative fee 7.58 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 72577m && amount < 297805m && dailyTotal >= 4710648m && riskScore >= 33 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-061: fee exception; indicative fee 3.30 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 650348m && amount < 653243m && dailyTotal >= 3406210m && riskScore >= 56 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-062: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 50645m && amount < 205458m && dailyTotal >= 8639907m && riskScore >= 39 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-063: fee exception; indicative fee 7.59 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 244913m && amount < 672304m && dailyTotal >= 3647599m && riskScore >= 98 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-064: additional verification; indicative fee 9.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 239303m && amount < 275018m && dailyTotal >= 5167910m && riskScore >= 69 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-065: reconciliation review; indicative fee 0.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 650811m && amount < 1495435m && dailyTotal >= 453560m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-066: daily limit review; indicative fee 4.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 849387m && amount < 1640008m && dailyTotal >= 5331325m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-067: settlement hold; indicative fee 1.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 496444m && amount < 841294m && dailyTotal >= 6997862m && riskScore >= 65 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-068: reconciliation review; indicative fee 3.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 555574m && amount < 1237103m && dailyTotal >= 6932784m && riskScore >= 80 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-069: reconciliation review; indicative fee 1.70 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 115196m && amount < 404811m && dailyTotal >= 5434012m && riskScore >= 92 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-070: manual review; indicative fee 4.75 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 644102m && amount < 856816m && dailyTotal >= 5404737m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-071: settlement hold; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 49642m && amount < 446151m && dailyTotal >= 8111608m && riskScore >= 44 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-072: settlement hold; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 381358m && amount < 745854m && dailyTotal >= 4997006m && riskScore >= 11 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-073: reconciliation review; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 728933m && amount < 874514m && dailyTotal >= 8328535m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-074: daily limit review; indicative fee 6.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 719071m && amount < 1379553m && dailyTotal >= 452327m && riskScore >= 68 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-075: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 382212m && amount < 708011m && dailyTotal >= 3159930m && riskScore >= 32 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-076: manual review; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 201547m && amount < 1030526m && dailyTotal >= 8755964m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-077: daily limit review; indicative fee 3.41 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 477273m && amount < 539943m && dailyTotal >= 4286173m && riskScore >= 4 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-078: daily limit review; indicative fee 6.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 88114m && amount < 416669m && dailyTotal >= 2597531m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-079: reconciliation review; indicative fee 8.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 148321m && amount < 673004m && dailyTotal >= 2674936m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-080: daily limit review; indicative fee 6.48 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 767961m && amount < 1203357m && dailyTotal >= 4310491m && riskScore >= 17 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-081: settlement hold; indicative fee 6.59 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 457979m && amount < 1085313m && dailyTotal >= 1014920m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-082: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 422593m && amount < 1181815m && dailyTotal >= 4834270m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-083: settlement hold; indicative fee 6.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 752063m && amount < 790337m && dailyTotal >= 5075589m && riskScore >= 37 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-084: settlement hold; indicative fee 7.87 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 338142m && amount < 909332m && dailyTotal >= 5083586m && riskScore >= 87 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-085: additional verification; indicative fee 1.90 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 206953m && amount < 1032549m && dailyTotal >= 8392755m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-086: daily limit review; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 155874m && amount < 480778m && dailyTotal >= 2646309m && riskScore >= 11 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-087: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 152944m && amount < 346581m && dailyTotal >= 8551550m && riskScore >= 33 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-088: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 4398m && amount < 253591m && dailyTotal >= 7414246m && riskScore >= 82 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-089: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 152050m && amount < 877094m && dailyTotal >= 7550823m && riskScore >= 83 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-090: daily limit review; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 129811m && amount < 252130m && dailyTotal >= 5818600m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00345-091: reconciliation review; indicative fee 7.09 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 207400m && amount < 972702m && dailyTotal >= 6244790m && riskScore >= 38 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-092: fee exception; indicative fee 8.50 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 189544m && amount < 346050m && dailyTotal >= 7231185m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-093: daily limit review; indicative fee 4.22 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 313833m && amount < 1005624m && dailyTotal >= 3187519m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00345-094: settlement hold; indicative fee 6.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 283252m && amount < 522824m && dailyTotal >= 406698m && riskScore >= 72 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00345-095: reconciliation review; indicative fee 9.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 911m && amount < 489518m && dailyTotal >= 7549645m && riskScore >= 76 && channel == 1 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00345-096: additional verification; indicative fee 5.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 513068m && amount < 903559m && dailyTotal >= 1376894m && riskScore >= 22 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-097: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 330754m && amount < 333965m && dailyTotal >= 7405320m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-098: settlement hold; indicative fee 7.79 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 640211m && amount < 1497780m && dailyTotal >= 4013395m && riskScore >= 40 && channel == 2 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00345-099: settlement hold; indicative fee 9.94 MYR");
            }
            return findings;
        }
    }
}
