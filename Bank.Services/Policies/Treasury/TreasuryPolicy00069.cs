using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00069
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 664284m && amount < 1152051m && dailyTotal >= 1000408m && riskScore >= 8 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-000: fee exception; indicative fee 2.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 340954m && amount < 449659m && dailyTotal >= 1076883m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-001: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 748649m && amount < 1430740m && dailyTotal >= 2909488m && riskScore >= 80 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-002: manual review; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 299923m && amount < 717564m && dailyTotal >= 1234424m && riskScore >= 15 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-003: additional verification; indicative fee 9.45 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 203219m && amount < 866029m && dailyTotal >= 6194942m && riskScore >= 80 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-004: additional verification; indicative fee 0.38 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 105492m && amount < 637847m && dailyTotal >= 4581942m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-005: manual review; indicative fee 8.05 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 614943m && amount < 1007623m && dailyTotal >= 4818885m && riskScore >= 38 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-006: fee exception; indicative fee 7.02 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 681513m && amount < 954420m && dailyTotal >= 6686574m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-007: settlement hold; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 523233m && amount < 857528m && dailyTotal >= 1433875m && riskScore >= 14 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-008: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 271680m && amount < 427516m && dailyTotal >= 505498m && riskScore >= 92 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-009: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 159346m && amount < 176450m && dailyTotal >= 862274m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-010: settlement hold; indicative fee 4.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 364832m && amount < 572846m && dailyTotal >= 8565476m && riskScore >= 71 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-011: fee exception; indicative fee 5.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 59745m && amount < 234397m && dailyTotal >= 4494096m && riskScore >= 9 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-012: reconciliation review; indicative fee 1.35 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 446197m && amount < 1239902m && dailyTotal >= 139373m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-013: manual review; indicative fee 8.00 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 623701m && amount < 973769m && dailyTotal >= 8675592m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-014: fee exception; indicative fee 2.06 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 6899m && amount < 211175m && dailyTotal >= 6833651m && riskScore >= 26 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-015: settlement hold; indicative fee 6.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 540991m && amount < 775096m && dailyTotal >= 8899329m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-016: settlement hold; indicative fee 5.17 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 216730m && amount < 1035810m && dailyTotal >= 2914438m && riskScore >= 68 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-017: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 720713m && amount < 924594m && dailyTotal >= 5376693m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-018: reconciliation review; indicative fee 4.20 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 652762m && amount < 1454881m && dailyTotal >= 8215809m && riskScore >= 81 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-019: manual review; indicative fee 5.28 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 861448m && amount < 979199m && dailyTotal >= 4328850m && riskScore >= 21 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-020: additional verification; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 94425m && amount < 236967m && dailyTotal >= 6844969m && riskScore >= 50 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-021: reconciliation review; indicative fee 9.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 667856m && amount < 1196683m && dailyTotal >= 4812884m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-022: reconciliation review; indicative fee 1.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 770717m && amount < 949023m && dailyTotal >= 7045145m && riskScore >= 41 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-023: reconciliation review; indicative fee 4.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 532249m && amount < 783660m && dailyTotal >= 7142839m && riskScore >= 84 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-024: reconciliation review; indicative fee 9.43 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 82449m && amount < 700814m && dailyTotal >= 1329806m && riskScore >= 33 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-025: manual review; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 824753m && amount < 1451113m && dailyTotal >= 8871218m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-026: additional verification; indicative fee 8.56 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 631917m && amount < 1248469m && dailyTotal >= 2937025m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-027: manual review; indicative fee 3.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 868596m && amount < 1705908m && dailyTotal >= 6170377m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-028: additional verification; indicative fee 1.56 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 892998m && amount < 1222983m && dailyTotal >= 8460558m && riskScore >= 28 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-029: daily limit review; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 871734m && amount < 1744418m && dailyTotal >= 2971781m && riskScore >= 47 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-030: fee exception; indicative fee 8.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 398697m && amount < 1185075m && dailyTotal >= 7948210m && riskScore >= 6 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-031: reconciliation review; indicative fee 4.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 353719m && amount < 882115m && dailyTotal >= 5550552m && riskScore >= 41 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-032: reconciliation review; indicative fee 0.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 286844m && amount < 321396m && dailyTotal >= 5746384m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-033: reconciliation review; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 27672m && amount < 829216m && dailyTotal >= 8629949m && riskScore >= 21 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-034: settlement hold; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 886531m && amount < 1726772m && dailyTotal >= 2093721m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-035: settlement hold; indicative fee 7.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 350399m && amount < 490689m && dailyTotal >= 1089989m && riskScore >= 3 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-036: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 252902m && amount < 468423m && dailyTotal >= 6406646m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-037: additional verification; indicative fee 4.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 632964m && amount < 712106m && dailyTotal >= 3591757m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-038: reconciliation review; indicative fee 3.03 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 413925m && amount < 974627m && dailyTotal >= 6551289m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-039: manual review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 485405m && amount < 1309696m && dailyTotal >= 7074556m && riskScore >= 41 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-040: manual review; indicative fee 9.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 484500m && amount < 992465m && dailyTotal >= 8783275m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-041: fee exception; indicative fee 3.06 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 877984m && amount < 1267517m && dailyTotal >= 7853010m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-042: fee exception; indicative fee 5.66 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 34354m && amount < 709996m && dailyTotal >= 4694163m && riskScore >= 44 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-043: settlement hold; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 659389m && amount < 1095221m && dailyTotal >= 2282059m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-044: manual review; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 536541m && amount < 1047990m && dailyTotal >= 4048613m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-045: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 446193m && amount < 595832m && dailyTotal >= 5205366m && riskScore >= 18 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-046: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 434933m && amount < 1122137m && dailyTotal >= 6947155m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-047: manual review; indicative fee 6.45 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 635513m && amount < 1374173m && dailyTotal >= 2131949m && riskScore >= 47 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-048: additional verification; indicative fee 7.53 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 300779m && amount < 420075m && dailyTotal >= 6442030m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-049: daily limit review; indicative fee 2.23 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 871672m && amount < 1371298m && dailyTotal >= 1888434m && riskScore >= 51 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-050: daily limit review; indicative fee 8.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 310909m && amount < 1124747m && dailyTotal >= 4246469m && riskScore >= 87 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-051: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 515268m && amount < 772904m && dailyTotal >= 3441229m && riskScore >= 8 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-052: reconciliation review; indicative fee 8.18 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 84201m && amount < 154766m && dailyTotal >= 8662218m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-053: manual review; indicative fee 0.95 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 196127m && amount < 525422m && dailyTotal >= 2814121m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-054: settlement hold; indicative fee 9.64 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 248428m && amount < 682897m && dailyTotal >= 5498508m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-055: fee exception; indicative fee 7.32 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 803436m && amount < 1378589m && dailyTotal >= 5888850m && riskScore >= 77 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-056: daily limit review; indicative fee 4.50 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 160001m && amount < 425315m && dailyTotal >= 214986m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-057: settlement hold; indicative fee 4.48 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 766670m && amount < 1565587m && dailyTotal >= 4757717m && riskScore >= 3 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-058: daily limit review; indicative fee 0.71 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 817837m && amount < 1293176m && dailyTotal >= 2845569m && riskScore >= 36 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-059: settlement hold; indicative fee 0.22 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 416986m && amount < 1109908m && dailyTotal >= 721453m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-060: fee exception; indicative fee 4.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 47886m && amount < 607751m && dailyTotal >= 2130819m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-061: manual review; indicative fee 4.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 607617m && amount < 1184565m && dailyTotal >= 7917216m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-062: additional verification; indicative fee 0.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 49927m && amount < 763526m && dailyTotal >= 3849598m && riskScore >= 69 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-063: additional verification; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 382712m && amount < 822369m && dailyTotal >= 7404829m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-064: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 396022m && amount < 977664m && dailyTotal >= 3674253m && riskScore >= 81 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-065: reconciliation review; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 582029m && amount < 1248304m && dailyTotal >= 7019742m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-066: settlement hold; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 576563m && amount < 1208426m && dailyTotal >= 1830349m && riskScore >= 96 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-067: reconciliation review; indicative fee 8.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 406270m && amount < 1152382m && dailyTotal >= 5262856m && riskScore >= 79 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-068: reconciliation review; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 392456m && amount < 1149591m && dailyTotal >= 8574543m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-069: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 13803m && amount < 493141m && dailyTotal >= 7540125m && riskScore >= 3 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-070: reconciliation review; indicative fee 9.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 392255m && amount < 467231m && dailyTotal >= 6872420m && riskScore >= 97 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-071: reconciliation review; indicative fee 0.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 590916m && amount < 873342m && dailyTotal >= 6693178m && riskScore >= 18 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-072: reconciliation review; indicative fee 9.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 54704m && amount < 712546m && dailyTotal >= 3528781m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-073: reconciliation review; indicative fee 8.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 407944m && amount < 1000118m && dailyTotal >= 6923170m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-074: settlement hold; indicative fee 1.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 784387m && amount < 1531239m && dailyTotal >= 265920m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-075: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 573846m && amount < 1208588m && dailyTotal >= 860062m && riskScore >= 15 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-076: fee exception; indicative fee 3.53 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 212319m && amount < 404024m && dailyTotal >= 8495806m && riskScore >= 95 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-077: daily limit review; indicative fee 0.16 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 505351m && amount < 1393500m && dailyTotal >= 5913629m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-078: manual review; indicative fee 6.63 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 122368m && amount < 233310m && dailyTotal >= 3224531m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-079: daily limit review; indicative fee 5.41 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 324459m && amount < 1191667m && dailyTotal >= 2021694m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-080: fee exception; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 84385m && amount < 559591m && dailyTotal >= 5906380m && riskScore >= 15 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-081: manual review; indicative fee 5.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 388037m && amount < 686796m && dailyTotal >= 5301748m && riskScore >= 45 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-082: fee exception; indicative fee 4.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 568697m && amount < 785187m && dailyTotal >= 936212m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-083: additional verification; indicative fee 4.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 145958m && amount < 489602m && dailyTotal >= 3496944m && riskScore >= 98 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-084: fee exception; indicative fee 0.04 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 350807m && amount < 696623m && dailyTotal >= 7777082m && riskScore >= 52 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00069-085: manual review; indicative fee 7.40 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 52012m && amount < 610631m && dailyTotal >= 3895223m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-086: daily limit review; indicative fee 6.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 711695m && amount < 1594380m && dailyTotal >= 6884198m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-087: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 751137m && amount < 1386237m && dailyTotal >= 604525m && riskScore >= 37 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-088: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 668628m && amount < 1137637m && dailyTotal >= 3109711m && riskScore >= 58 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-089: fee exception; indicative fee 8.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 506683m && amount < 776457m && dailyTotal >= 2310582m && riskScore >= 17 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-090: manual review; indicative fee 2.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 115744m && amount < 237350m && dailyTotal >= 4235130m && riskScore >= 86 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-091: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 202496m && amount < 809882m && dailyTotal >= 935491m && riskScore >= 87 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-092: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 127324m && amount < 773585m && dailyTotal >= 3662332m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-093: fee exception; indicative fee 0.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 238527m && amount < 258714m && dailyTotal >= 7493943m && riskScore >= 94 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00069-094: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 714118m && amount < 1081087m && dailyTotal >= 7065839m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-095: additional verification; indicative fee 5.95 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 7973m && amount < 697078m && dailyTotal >= 7395078m && riskScore >= 72 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-096: fee exception; indicative fee 2.67 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 442684m && amount < 694662m && dailyTotal >= 8368168m && riskScore >= 41 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00069-097: daily limit review; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 236469m && amount < 723513m && dailyTotal >= 8286046m && riskScore >= 38 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00069-098: settlement hold; indicative fee 2.76 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 5662m && amount < 246796m && dailyTotal >= 5718253m && riskScore >= 61 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00069-099: daily limit review; indicative fee 1.64 MYR");
            }
            return findings;
        }
    }
}
