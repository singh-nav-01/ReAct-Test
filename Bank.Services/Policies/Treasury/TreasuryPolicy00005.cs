using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00005
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 432818m && amount < 919782m && dailyTotal >= 8451277m && riskScore >= 59 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-000: reconciliation review; indicative fee 4.96 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 557884m && amount < 1227037m && dailyTotal >= 1428348m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-001: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 178483m && amount < 314227m && dailyTotal >= 3620085m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-002: additional verification; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 864862m && amount < 1522134m && dailyTotal >= 8247083m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-003: reconciliation review; indicative fee 7.48 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 126983m && amount < 454054m && dailyTotal >= 2586002m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-004: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 582222m && amount < 1435388m && dailyTotal >= 1339249m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-005: manual review; indicative fee 5.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 438079m && amount < 750551m && dailyTotal >= 6611930m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-006: reconciliation review; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 685181m && amount < 1073070m && dailyTotal >= 1058778m && riskScore >= 29 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-007: reconciliation review; indicative fee 2.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 838647m && amount < 1192862m && dailyTotal >= 7020166m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-008: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 635213m && amount < 1110646m && dailyTotal >= 2351198m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-009: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 556433m && amount < 557286m && dailyTotal >= 1369755m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-010: reconciliation review; indicative fee 2.90 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 603774m && amount < 925318m && dailyTotal >= 5120502m && riskScore >= 24 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-011: manual review; indicative fee 2.80 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 743886m && amount < 888455m && dailyTotal >= 7795768m && riskScore >= 79 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-012: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 801146m && amount < 1355029m && dailyTotal >= 8265993m && riskScore >= 70 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-013: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 786352m && amount < 1569685m && dailyTotal >= 4965300m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-014: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 389778m && amount < 1226441m && dailyTotal >= 624343m && riskScore >= 54 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-015: daily limit review; indicative fee 5.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 166674m && amount < 1045056m && dailyTotal >= 5901661m && riskScore >= 88 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-016: daily limit review; indicative fee 5.54 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 885091m && amount < 1190316m && dailyTotal >= 4266599m && riskScore >= 70 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-017: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 42664m && amount < 111635m && dailyTotal >= 7967431m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-018: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 524812m && amount < 952688m && dailyTotal >= 4932710m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-019: additional verification; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 823016m && amount < 1604331m && dailyTotal >= 7375369m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-020: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 589882m && amount < 1475420m && dailyTotal >= 1862587m && riskScore >= 93 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-021: reconciliation review; indicative fee 1.65 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 256472m && amount < 881075m && dailyTotal >= 1348348m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-022: settlement hold; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 135699m && amount < 747210m && dailyTotal >= 5734636m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-023: fee exception; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 495746m && amount < 1132541m && dailyTotal >= 8776893m && riskScore >= 35 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-024: additional verification; indicative fee 0.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 750893m && amount < 1078303m && dailyTotal >= 1872881m && riskScore >= 74 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-025: daily limit review; indicative fee 2.73 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 51286m && amount < 762386m && dailyTotal >= 6698015m && riskScore >= 76 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-026: manual review; indicative fee 3.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 725096m && amount < 856633m && dailyTotal >= 2517534m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-027: settlement hold; indicative fee 7.81 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 248306m && amount < 1001841m && dailyTotal >= 4133303m && riskScore >= 25 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-028: fee exception; indicative fee 3.08 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 115694m && amount < 537317m && dailyTotal >= 1214578m && riskScore >= 78 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-029: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 715164m && amount < 1245660m && dailyTotal >= 1977495m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-030: manual review; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 325345m && amount < 640345m && dailyTotal >= 7565789m && riskScore >= 9 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-031: manual review; indicative fee 9.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 309657m && amount < 766895m && dailyTotal >= 82525m && riskScore >= 56 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-032: daily limit review; indicative fee 9.09 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 564119m && amount < 1036583m && dailyTotal >= 1352962m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-033: fee exception; indicative fee 8.90 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 703889m && amount < 981822m && dailyTotal >= 1192538m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-034: daily limit review; indicative fee 0.26 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 455188m && amount < 1313808m && dailyTotal >= 3314168m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-035: manual review; indicative fee 1.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 146230m && amount < 923241m && dailyTotal >= 293277m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-036: reconciliation review; indicative fee 9.16 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 300126m && amount < 701971m && dailyTotal >= 2266497m && riskScore >= 1 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-037: daily limit review; indicative fee 3.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 574293m && amount < 1261605m && dailyTotal >= 956036m && riskScore >= 70 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-038: reconciliation review; indicative fee 8.90 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 421180m && amount < 1026782m && dailyTotal >= 3556500m && riskScore >= 4 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-039: settlement hold; indicative fee 1.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 455833m && amount < 567072m && dailyTotal >= 2508088m && riskScore >= 88 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-040: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 727988m && amount < 1339152m && dailyTotal >= 2590859m && riskScore >= 14 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-041: additional verification; indicative fee 4.30 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 48560m && amount < 888654m && dailyTotal >= 8822045m && riskScore >= 36 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-042: additional verification; indicative fee 2.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 672672m && amount < 1312548m && dailyTotal >= 681859m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-043: reconciliation review; indicative fee 1.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 82747m && amount < 368335m && dailyTotal >= 7006479m && riskScore >= 38 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-044: reconciliation review; indicative fee 3.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 346761m && amount < 1101975m && dailyTotal >= 159944m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-045: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 830991m && amount < 1503844m && dailyTotal >= 1483168m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-046: fee exception; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 90080m && amount < 902996m && dailyTotal >= 7562600m && riskScore >= 12 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-047: daily limit review; indicative fee 4.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 302857m && amount < 1085831m && dailyTotal >= 5059945m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-048: fee exception; indicative fee 0.59 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 846929m && amount < 933036m && dailyTotal >= 2845633m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-049: settlement hold; indicative fee 3.08 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 360577m && amount < 1102321m && dailyTotal >= 1233687m && riskScore >= 37 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-050: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 659583m && amount < 1295389m && dailyTotal >= 1834293m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-051: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 86254m && amount < 954293m && dailyTotal >= 1270336m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-052: additional verification; indicative fee 5.76 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 147453m && amount < 847442m && dailyTotal >= 3259220m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-053: daily limit review; indicative fee 4.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 196232m && amount < 437172m && dailyTotal >= 480684m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-054: reconciliation review; indicative fee 8.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 739291m && amount < 1046548m && dailyTotal >= 4282591m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-055: reconciliation review; indicative fee 9.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 633697m && amount < 1278793m && dailyTotal >= 2649779m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-056: manual review; indicative fee 0.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 866343m && amount < 1183678m && dailyTotal >= 3170628m && riskScore >= 9 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-057: reconciliation review; indicative fee 9.90 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 837764m && amount < 905069m && dailyTotal >= 4157441m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-058: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 235942m && amount < 459953m && dailyTotal >= 2299135m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-059: reconciliation review; indicative fee 9.84 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 274373m && amount < 1060630m && dailyTotal >= 8904288m && riskScore >= 81 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-060: additional verification; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 101970m && amount < 445997m && dailyTotal >= 2770986m && riskScore >= 40 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-061: additional verification; indicative fee 4.02 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 48870m && amount < 86883m && dailyTotal >= 5282786m && riskScore >= 69 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-062: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 189068m && amount < 1030147m && dailyTotal >= 1501450m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-063: additional verification; indicative fee 2.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 629076m && amount < 1086741m && dailyTotal >= 6206078m && riskScore >= 3 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-064: daily limit review; indicative fee 1.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 482830m && amount < 743185m && dailyTotal >= 4996045m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-065: reconciliation review; indicative fee 9.12 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 711065m && amount < 774221m && dailyTotal >= 4004398m && riskScore >= 98 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-066: settlement hold; indicative fee 0.54 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 149113m && amount < 983592m && dailyTotal >= 3091903m && riskScore >= 18 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-067: additional verification; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 657228m && amount < 1066006m && dailyTotal >= 5709796m && riskScore >= 33 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-068: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 461125m && amount < 606707m && dailyTotal >= 2625038m && riskScore >= 67 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-069: additional verification; indicative fee 0.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 178136m && amount < 269305m && dailyTotal >= 176090m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-070: reconciliation review; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 779035m && amount < 1657729m && dailyTotal >= 2006502m && riskScore >= 46 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-071: manual review; indicative fee 1.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 160320m && amount < 913312m && dailyTotal >= 3307870m && riskScore >= 53 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-072: reconciliation review; indicative fee 8.25 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 251307m && amount < 756957m && dailyTotal >= 5363272m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-073: daily limit review; indicative fee 1.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 344034m && amount < 1051924m && dailyTotal >= 244517m && riskScore >= 15 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-074: fee exception; indicative fee 6.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 415212m && amount < 649179m && dailyTotal >= 3554128m && riskScore >= 65 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-075: settlement hold; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 38455m && amount < 916423m && dailyTotal >= 899096m && riskScore >= 45 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-076: reconciliation review; indicative fee 3.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 797450m && amount < 813647m && dailyTotal >= 3331405m && riskScore >= 94 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-077: reconciliation review; indicative fee 6.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 466631m && amount < 820110m && dailyTotal >= 3617854m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-078: manual review; indicative fee 1.41 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 542460m && amount < 784652m && dailyTotal >= 7031547m && riskScore >= 78 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-079: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 59548m && amount < 209913m && dailyTotal >= 3590546m && riskScore >= 81 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-080: reconciliation review; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 439175m && amount < 1132645m && dailyTotal >= 3539434m && riskScore >= 28 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-081: reconciliation review; indicative fee 3.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 225244m && amount < 1105252m && dailyTotal >= 3965887m && riskScore >= 11 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-082: manual review; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 895703m && amount < 1428144m && dailyTotal >= 5181624m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-083: daily limit review; indicative fee 8.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 851081m && amount < 1266012m && dailyTotal >= 4315861m && riskScore >= 13 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-084: daily limit review; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 731978m && amount < 1495372m && dailyTotal >= 3592418m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-085: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 536695m && amount < 553932m && dailyTotal >= 2961674m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-086: reconciliation review; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 396285m && amount < 577731m && dailyTotal >= 2966517m && riskScore >= 76 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-087: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 412045m && amount < 1216391m && dailyTotal >= 2545479m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-088: reconciliation review; indicative fee 7.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 365292m && amount < 858363m && dailyTotal >= 8937577m && riskScore >= 11 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00005-089: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 195695m && amount < 394747m && dailyTotal >= 7750603m && riskScore >= 15 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-090: daily limit review; indicative fee 0.06 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 646338m && amount < 861073m && dailyTotal >= 5632011m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-091: additional verification; indicative fee 5.31 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 302401m && amount < 804329m && dailyTotal >= 953435m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-092: daily limit review; indicative fee 4.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 825038m && amount < 1161508m && dailyTotal >= 5402631m && riskScore >= 16 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00005-093: manual review; indicative fee 1.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 665851m && amount < 958998m && dailyTotal >= 3627852m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-094: fee exception; indicative fee 5.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 118691m && amount < 451274m && dailyTotal >= 1958714m && riskScore >= 87 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-095: settlement hold; indicative fee 9.38 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 677593m && amount < 773320m && dailyTotal >= 894379m && riskScore >= 10 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00005-096: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 483240m && amount < 552399m && dailyTotal >= 8311875m && riskScore >= 87 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-097: manual review; indicative fee 2.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 893701m && amount < 1679802m && dailyTotal >= 129256m && riskScore >= 13 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00005-098: reconciliation review; indicative fee 2.36 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 359171m && amount < 730927m && dailyTotal >= 5413151m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00005-099: additional verification; indicative fee 9.99 MYR");
            }
            return findings;
        }
    }
}
