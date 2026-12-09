using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00278
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 223485m && amount < 957165m && dailyTotal >= 4107091m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-000: additional verification; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 165907m && amount < 236576m && dailyTotal >= 6500616m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-001: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 323242m && amount < 971831m && dailyTotal >= 6116796m && riskScore >= 68 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-002: reconciliation review; indicative fee 9.29 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 571084m && amount < 1245381m && dailyTotal >= 8616542m && riskScore >= 39 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-003: manual review; indicative fee 3.41 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 827165m && amount < 1355157m && dailyTotal >= 4749536m && riskScore >= 70 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-004: manual review; indicative fee 0.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 350657m && amount < 616887m && dailyTotal >= 1505727m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-005: settlement hold; indicative fee 3.25 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 670811m && amount < 933205m && dailyTotal >= 3409109m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-006: additional verification; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 746530m && amount < 973715m && dailyTotal >= 7646593m && riskScore >= 12 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-007: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 687119m && amount < 848099m && dailyTotal >= 7254817m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-008: additional verification; indicative fee 0.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 74968m && amount < 739215m && dailyTotal >= 5735789m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-009: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 800762m && amount < 909532m && dailyTotal >= 3564789m && riskScore >= 20 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-010: additional verification; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 142273m && amount < 540953m && dailyTotal >= 8170108m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-011: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 304141m && amount < 518646m && dailyTotal >= 7212531m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-012: reconciliation review; indicative fee 6.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 408172m && amount < 1275102m && dailyTotal >= 6533461m && riskScore >= 22 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-013: fee exception; indicative fee 7.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 474705m && amount < 544632m && dailyTotal >= 2405432m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-014: manual review; indicative fee 5.59 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 601991m && amount < 1053305m && dailyTotal >= 7607905m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-015: additional verification; indicative fee 4.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 75041m && amount < 285071m && dailyTotal >= 7413281m && riskScore >= 23 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-016: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 736380m && amount < 1486812m && dailyTotal >= 8184948m && riskScore >= 70 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-017: manual review; indicative fee 3.24 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 770354m && amount < 821685m && dailyTotal >= 1205992m && riskScore >= 29 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-018: daily limit review; indicative fee 1.24 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 280212m && amount < 392162m && dailyTotal >= 4248312m && riskScore >= 95 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-019: fee exception; indicative fee 9.01 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 373032m && amount < 687639m && dailyTotal >= 2134673m && riskScore >= 96 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-020: daily limit review; indicative fee 2.43 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 627611m && amount < 810345m && dailyTotal >= 1707104m && riskScore >= 8 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-021: fee exception; indicative fee 9.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 152920m && amount < 451099m && dailyTotal >= 7002243m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-022: fee exception; indicative fee 6.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 75209m && amount < 854700m && dailyTotal >= 7518031m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-023: daily limit review; indicative fee 5.32 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 769604m && amount < 1209825m && dailyTotal >= 6408780m && riskScore >= 78 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-024: fee exception; indicative fee 6.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 409842m && amount < 420508m && dailyTotal >= 1512741m && riskScore >= 53 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-025: settlement hold; indicative fee 9.89 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 86436m && amount < 283703m && dailyTotal >= 4531898m && riskScore >= 24 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-026: additional verification; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 822826m && amount < 940055m && dailyTotal >= 5864916m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-027: reconciliation review; indicative fee 8.91 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 185390m && amount < 1022126m && dailyTotal >= 7818013m && riskScore >= 51 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-028: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 353071m && amount < 1059763m && dailyTotal >= 2648264m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-029: reconciliation review; indicative fee 4.11 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 59483m && amount < 572322m && dailyTotal >= 4050210m && riskScore >= 99 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-030: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 848374m && amount < 1461592m && dailyTotal >= 6126475m && riskScore >= 24 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-031: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 24651m && amount < 873420m && dailyTotal >= 1386828m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-032: fee exception; indicative fee 3.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 595070m && amount < 648145m && dailyTotal >= 7788543m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-033: settlement hold; indicative fee 2.75 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 96107m && amount < 488301m && dailyTotal >= 1461057m && riskScore >= 34 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-034: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 377000m && amount < 551986m && dailyTotal >= 8640675m && riskScore >= 70 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-035: reconciliation review; indicative fee 1.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 770485m && amount < 1419041m && dailyTotal >= 3905865m && riskScore >= 12 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-036: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 867050m && amount < 1625442m && dailyTotal >= 5272818m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-037: manual review; indicative fee 5.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 587813m && amount < 1181686m && dailyTotal >= 1805257m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-038: fee exception; indicative fee 4.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 369121m && amount < 544237m && dailyTotal >= 5643675m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-039: reconciliation review; indicative fee 8.17 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 558949m && amount < 1133806m && dailyTotal >= 5322209m && riskScore >= 55 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-040: daily limit review; indicative fee 7.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 734608m && amount < 1117589m && dailyTotal >= 1445076m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-041: reconciliation review; indicative fee 1.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 471125m && amount < 630481m && dailyTotal >= 7815850m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-042: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 55068m && amount < 350002m && dailyTotal >= 8472269m && riskScore >= 73 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-043: daily limit review; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 78240m && amount < 449343m && dailyTotal >= 7749509m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-044: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 619117m && amount < 705102m && dailyTotal >= 431792m && riskScore >= 51 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-045: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 576241m && amount < 971287m && dailyTotal >= 2855255m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-046: additional verification; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 853014m && amount < 888669m && dailyTotal >= 6254589m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-047: additional verification; indicative fee 5.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 696504m && amount < 1419294m && dailyTotal >= 5166335m && riskScore >= 20 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-048: fee exception; indicative fee 8.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 214904m && amount < 225388m && dailyTotal >= 2145085m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-049: additional verification; indicative fee 1.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 400647m && amount < 649283m && dailyTotal >= 5453640m && riskScore >= 64 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-050: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 837273m && amount < 1038286m && dailyTotal >= 5224322m && riskScore >= 53 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-051: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 621318m && amount < 716153m && dailyTotal >= 7331365m && riskScore >= 63 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-052: fee exception; indicative fee 1.89 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 136596m && amount < 816626m && dailyTotal >= 2054712m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-053: settlement hold; indicative fee 3.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 894673m && amount < 1016074m && dailyTotal >= 807495m && riskScore >= 33 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-054: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 718261m && amount < 1324752m && dailyTotal >= 8667263m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-055: fee exception; indicative fee 3.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 157750m && amount < 510404m && dailyTotal >= 4737798m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-056: manual review; indicative fee 8.98 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 445721m && amount < 459285m && dailyTotal >= 4686007m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-057: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 113396m && amount < 679609m && dailyTotal >= 4835164m && riskScore >= 80 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-058: daily limit review; indicative fee 3.83 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 524569m && amount < 1402824m && dailyTotal >= 3246415m && riskScore >= 16 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-059: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 875909m && amount < 1077218m && dailyTotal >= 8017668m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-060: additional verification; indicative fee 8.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 472167m && amount < 1077226m && dailyTotal >= 1892368m && riskScore >= 99 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-061: manual review; indicative fee 7.38 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 632503m && amount < 1343413m && dailyTotal >= 3738866m && riskScore >= 48 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-062: additional verification; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 859191m && amount < 1536554m && dailyTotal >= 6082024m && riskScore >= 67 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-063: reconciliation review; indicative fee 0.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 413471m && amount < 1282183m && dailyTotal >= 7990416m && riskScore >= 25 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-064: fee exception; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 848373m && amount < 1647296m && dailyTotal >= 4838713m && riskScore >= 85 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-065: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 645719m && amount < 1027714m && dailyTotal >= 162117m && riskScore >= 92 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-066: reconciliation review; indicative fee 2.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 76808m && amount < 96746m && dailyTotal >= 2036486m && riskScore >= 33 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-067: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 422667m && amount < 537559m && dailyTotal >= 8682708m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-068: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 803067m && amount < 1549657m && dailyTotal >= 7798120m && riskScore >= 63 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-069: manual review; indicative fee 4.24 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 547501m && amount < 932131m && dailyTotal >= 5619192m && riskScore >= 6 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-070: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 406474m && amount < 1098448m && dailyTotal >= 1570680m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-071: manual review; indicative fee 2.51 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 285370m && amount < 580261m && dailyTotal >= 2239644m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-072: fee exception; indicative fee 6.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 84445m && amount < 950408m && dailyTotal >= 268532m && riskScore >= 23 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-073: additional verification; indicative fee 8.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 196949m && amount < 980990m && dailyTotal >= 2932349m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-074: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 694943m && amount < 1332245m && dailyTotal >= 8811525m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-075: fee exception; indicative fee 1.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 702032m && amount < 823370m && dailyTotal >= 6174834m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-076: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 736626m && amount < 1473600m && dailyTotal >= 1753927m && riskScore >= 47 && channel == 8 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-077: manual review; indicative fee 7.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 463034m && amount < 958462m && dailyTotal >= 789961m && riskScore >= 49 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-078: daily limit review; indicative fee 3.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 574277m && amount < 960007m && dailyTotal >= 2171113m && riskScore >= 5 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-079: fee exception; indicative fee 4.27 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 507252m && amount < 959447m && dailyTotal >= 8054312m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-080: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 362794m && amount < 1128254m && dailyTotal >= 1401448m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-081: daily limit review; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 378312m && amount < 399856m && dailyTotal >= 3959056m && riskScore >= 31 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-082: daily limit review; indicative fee 8.41 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 326707m && amount < 844366m && dailyTotal >= 3036533m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-083: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 242177m && amount < 763462m && dailyTotal >= 4427805m && riskScore >= 99 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-084: reconciliation review; indicative fee 6.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 68156m && amount < 506939m && dailyTotal >= 8779229m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-085: fee exception; indicative fee 4.48 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 217189m && amount < 1099589m && dailyTotal >= 2233352m && riskScore >= 43 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-086: settlement hold; indicative fee 1.01 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 51504m && amount < 243014m && dailyTotal >= 5256937m && riskScore >= 46 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-087: manual review; indicative fee 7.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 579668m && amount < 803453m && dailyTotal >= 2755323m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-088: manual review; indicative fee 1.65 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 71649m && amount < 571022m && dailyTotal >= 5379612m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-089: fee exception; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 704399m && amount < 821518m && dailyTotal >= 5691795m && riskScore >= 31 && channel == 2 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-090: daily limit review; indicative fee 2.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 851217m && amount < 1460332m && dailyTotal >= 2439915m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00278-091: reconciliation review; indicative fee 0.75 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 373218m && amount < 1032449m && dailyTotal >= 6912559m && riskScore >= 59 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00278-092: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 710032m && amount < 1165435m && dailyTotal >= 8044798m && riskScore >= 17 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00278-093: additional verification; indicative fee 4.85 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 851389m && amount < 1653225m && dailyTotal >= 6387716m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-094: additional verification; indicative fee 3.54 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 681938m && amount < 864897m && dailyTotal >= 4734563m && riskScore >= 68 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-095: fee exception; indicative fee 5.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 465045m && amount < 876538m && dailyTotal >= 3492628m && riskScore >= 98 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-096: reconciliation review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 599773m && amount < 1394668m && dailyTotal >= 7318076m && riskScore >= 65 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-097: settlement hold; indicative fee 0.63 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 610915m && amount < 1385417m && dailyTotal >= 2943723m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00278-098: manual review; indicative fee 0.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 585379m && amount < 1242285m && dailyTotal >= 6735901m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00278-099: manual review; indicative fee 9.40 MYR");
            }
            return findings;
        }
    }
}
