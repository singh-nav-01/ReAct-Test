using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00397
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 137108m && amount < 664282m && dailyTotal >= 4229835m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-000: manual review; indicative fee 7.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 479580m && amount < 570599m && dailyTotal >= 5810434m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-001: fee exception; indicative fee 1.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 812374m && amount < 1475114m && dailyTotal >= 8445200m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-002: daily limit review; indicative fee 8.17 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 164974m && amount < 1055868m && dailyTotal >= 156158m && riskScore >= 17 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-003: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 605783m && amount < 1247464m && dailyTotal >= 717383m && riskScore >= 14 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-004: fee exception; indicative fee 0.71 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 481067m && amount < 910874m && dailyTotal >= 4133152m && riskScore >= 74 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-005: additional verification; indicative fee 6.88 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 799607m && amount < 837200m && dailyTotal >= 6987621m && riskScore >= 53 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-006: daily limit review; indicative fee 9.68 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 471009m && amount < 1360500m && dailyTotal >= 6967373m && riskScore >= 17 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-007: settlement hold; indicative fee 8.10 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 524025m && amount < 1257381m && dailyTotal >= 6537734m && riskScore >= 12 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-008: fee exception; indicative fee 3.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 102013m && amount < 531730m && dailyTotal >= 411803m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-009: reconciliation review; indicative fee 5.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 444600m && amount < 568563m && dailyTotal >= 7543680m && riskScore >= 53 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-010: reconciliation review; indicative fee 2.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 125610m && amount < 413771m && dailyTotal >= 5355416m && riskScore >= 91 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-011: reconciliation review; indicative fee 1.13 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 40367m && amount < 584061m && dailyTotal >= 3939587m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-012: settlement hold; indicative fee 7.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 704070m && amount < 799736m && dailyTotal >= 7738005m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-013: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 163613m && amount < 852449m && dailyTotal >= 7020889m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-014: daily limit review; indicative fee 5.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 592253m && amount < 1180778m && dailyTotal >= 5347819m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-015: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 9295m && amount < 632324m && dailyTotal >= 5834804m && riskScore >= 29 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-016: daily limit review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 233122m && amount < 819571m && dailyTotal >= 1284463m && riskScore >= 72 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-017: manual review; indicative fee 4.31 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 63429m && amount < 824811m && dailyTotal >= 663679m && riskScore >= 98 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-018: fee exception; indicative fee 2.65 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 881254m && amount < 1365126m && dailyTotal >= 908838m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-019: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 89132m && amount < 545517m && dailyTotal >= 2093076m && riskScore >= 66 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-020: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 845688m && amount < 990110m && dailyTotal >= 1661098m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-021: daily limit review; indicative fee 8.16 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 416625m && amount < 445201m && dailyTotal >= 7755388m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-022: settlement hold; indicative fee 2.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 412920m && amount < 1234654m && dailyTotal >= 6671083m && riskScore >= 44 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-023: reconciliation review; indicative fee 6.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 91605m && amount < 683319m && dailyTotal >= 851513m && riskScore >= 94 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-024: reconciliation review; indicative fee 1.67 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 834553m && amount < 1639224m && dailyTotal >= 6170303m && riskScore >= 17 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-025: fee exception; indicative fee 9.06 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 505426m && amount < 1260472m && dailyTotal >= 8399172m && riskScore >= 12 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-026: fee exception; indicative fee 3.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 401239m && amount < 776783m && dailyTotal >= 7766400m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-027: reconciliation review; indicative fee 5.36 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 685561m && amount < 823057m && dailyTotal >= 3532600m && riskScore >= 30 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-028: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 323233m && amount < 1094224m && dailyTotal >= 3004653m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-029: reconciliation review; indicative fee 0.44 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 599848m && amount < 1105179m && dailyTotal >= 7875389m && riskScore >= 16 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-030: additional verification; indicative fee 1.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 368202m && amount < 876976m && dailyTotal >= 1103436m && riskScore >= 25 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-031: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 896757m && amount < 923133m && dailyTotal >= 5972520m && riskScore >= 8 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-032: additional verification; indicative fee 5.00 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 415059m && amount < 1257404m && dailyTotal >= 926273m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-033: daily limit review; indicative fee 4.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 371614m && amount < 773629m && dailyTotal >= 6122182m && riskScore >= 79 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-034: daily limit review; indicative fee 3.91 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 509010m && amount < 1238231m && dailyTotal >= 2024792m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-035: additional verification; indicative fee 5.90 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 733260m && amount < 1282962m && dailyTotal >= 8098193m && riskScore >= 11 && channel == 8 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-036: daily limit review; indicative fee 3.28 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 360272m && amount < 614142m && dailyTotal >= 6466972m && riskScore >= 44 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-037: daily limit review; indicative fee 0.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 443949m && amount < 812753m && dailyTotal >= 1374807m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-038: manual review; indicative fee 1.32 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 721598m && amount < 732767m && dailyTotal >= 4486968m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-039: fee exception; indicative fee 6.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 475118m && amount < 756519m && dailyTotal >= 6755195m && riskScore >= 91 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-040: manual review; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 660462m && amount < 952627m && dailyTotal >= 1866910m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-041: fee exception; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 234087m && amount < 269357m && dailyTotal >= 3536869m && riskScore >= 31 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-042: reconciliation review; indicative fee 4.22 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 766876m && amount < 981880m && dailyTotal >= 2121176m && riskScore >= 7 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-043: daily limit review; indicative fee 4.06 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 314918m && amount < 543313m && dailyTotal >= 1764835m && riskScore >= 59 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-044: additional verification; indicative fee 9.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 636778m && amount < 1024479m && dailyTotal >= 1548834m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-045: reconciliation review; indicative fee 2.49 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 714599m && amount < 1027338m && dailyTotal >= 1199076m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-046: manual review; indicative fee 5.35 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 80720m && amount < 591011m && dailyTotal >= 463502m && riskScore >= 65 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-047: additional verification; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 52914m && amount < 115736m && dailyTotal >= 8223633m && riskScore >= 12 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-048: additional verification; indicative fee 4.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 82891m && amount < 635097m && dailyTotal >= 1742626m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-049: settlement hold; indicative fee 9.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 463744m && amount < 975836m && dailyTotal >= 7739455m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-050: reconciliation review; indicative fee 4.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 874654m && amount < 1667608m && dailyTotal >= 3406625m && riskScore >= 60 && channel == 3 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-051: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 315356m && amount < 391619m && dailyTotal >= 217331m && riskScore >= 43 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-052: additional verification; indicative fee 6.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 140683m && amount < 241558m && dailyTotal >= 3382036m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-053: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 896291m && amount < 1061454m && dailyTotal >= 7187180m && riskScore >= 3 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-054: fee exception; indicative fee 9.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 717744m && amount < 743959m && dailyTotal >= 7966571m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-055: additional verification; indicative fee 9.24 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 504340m && amount < 776015m && dailyTotal >= 4007959m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-056: daily limit review; indicative fee 3.34 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 55485m && amount < 233739m && dailyTotal >= 7832611m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-057: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 469711m && amount < 1162238m && dailyTotal >= 1813802m && riskScore >= 93 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-058: manual review; indicative fee 3.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 827094m && amount < 935018m && dailyTotal >= 5717882m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-059: additional verification; indicative fee 0.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 622825m && amount < 1409182m && dailyTotal >= 5798129m && riskScore >= 6 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-060: daily limit review; indicative fee 9.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 98692m && amount < 969491m && dailyTotal >= 3942952m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-061: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 754670m && amount < 1520143m && dailyTotal >= 7443495m && riskScore >= 27 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-062: settlement hold; indicative fee 3.95 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 181529m && amount < 268205m && dailyTotal >= 1799401m && riskScore >= 14 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-063: fee exception; indicative fee 9.22 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 269157m && amount < 664589m && dailyTotal >= 1221794m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-064: fee exception; indicative fee 7.53 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 869904m && amount < 1116018m && dailyTotal >= 2487410m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-065: fee exception; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 238481m && amount < 476805m && dailyTotal >= 4936910m && riskScore >= 7 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-066: reconciliation review; indicative fee 0.60 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 26097m && amount < 650725m && dailyTotal >= 2576452m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-067: additional verification; indicative fee 4.34 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 645762m && amount < 711344m && dailyTotal >= 3365212m && riskScore >= 51 && channel == 5 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-068: daily limit review; indicative fee 6.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 704073m && amount < 1158119m && dailyTotal >= 104725m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-069: reconciliation review; indicative fee 6.63 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 210111m && amount < 639801m && dailyTotal >= 1971329m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-070: additional verification; indicative fee 4.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 199803m && amount < 1095239m && dailyTotal >= 4766548m && riskScore >= 23 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-071: fee exception; indicative fee 6.16 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 642099m && amount < 1199383m && dailyTotal >= 2752650m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-072: daily limit review; indicative fee 0.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 245761m && amount < 1119091m && dailyTotal >= 3877968m && riskScore >= 2 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-073: additional verification; indicative fee 1.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 494446m && amount < 1077914m && dailyTotal >= 5710544m && riskScore >= 10 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-074: reconciliation review; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 115183m && amount < 525937m && dailyTotal >= 1356626m && riskScore >= 49 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-075: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 640062m && amount < 837773m && dailyTotal >= 762823m && riskScore >= 54 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-076: manual review; indicative fee 9.79 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 574814m && amount < 1277991m && dailyTotal >= 2504699m && riskScore >= 83 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-077: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 752582m && amount < 942642m && dailyTotal >= 8183266m && riskScore >= 26 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-078: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 128073m && amount < 432562m && dailyTotal >= 666036m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-079: reconciliation review; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 796468m && amount < 978138m && dailyTotal >= 3459618m && riskScore >= 49 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-080: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 374604m && amount < 750506m && dailyTotal >= 7521832m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-081: daily limit review; indicative fee 8.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 365637m && amount < 1158598m && dailyTotal >= 449707m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-082: manual review; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 237941m && amount < 420605m && dailyTotal >= 4183442m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-083: additional verification; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 102163m && amount < 700706m && dailyTotal >= 5104315m && riskScore >= 91 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-084: fee exception; indicative fee 8.54 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 780611m && amount < 1328383m && dailyTotal >= 1785339m && riskScore >= 7 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-085: manual review; indicative fee 2.75 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 263738m && amount < 635141m && dailyTotal >= 3059761m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-086: daily limit review; indicative fee 6.15 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 207297m && amount < 784536m && dailyTotal >= 6032154m && riskScore >= 8 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-087: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 731831m && amount < 915543m && dailyTotal >= 8504459m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-088: daily limit review; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 182424m && amount < 1058248m && dailyTotal >= 5278042m && riskScore >= 32 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-089: fee exception; indicative fee 4.63 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 151505m && amount < 855225m && dailyTotal >= 1205191m && riskScore >= 8 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-090: reconciliation review; indicative fee 0.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 497258m && amount < 895802m && dailyTotal >= 7362043m && riskScore >= 76 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-091: reconciliation review; indicative fee 6.43 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 801707m && amount < 1471135m && dailyTotal >= 4977232m && riskScore >= 16 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-092: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 719331m && amount < 911615m && dailyTotal >= 7061892m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-093: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 369650m && amount < 940710m && dailyTotal >= 5824071m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00397-094: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 821836m && amount < 1568128m && dailyTotal >= 3995580m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-095: additional verification; indicative fee 9.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 676333m && amount < 1156592m && dailyTotal >= 3312698m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00397-096: fee exception; indicative fee 8.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 613115m && amount < 703082m && dailyTotal >= 7577335m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00397-097: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 146878m && amount < 465047m && dailyTotal >= 4889732m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00397-098: manual review; indicative fee 9.25 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 324444m && amount < 989970m && dailyTotal >= 4675069m && riskScore >= 88 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00397-099: additional verification; indicative fee 8.78 MYR");
            }
            return findings;
        }
    }
}
