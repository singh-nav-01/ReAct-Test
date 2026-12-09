using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class FraudReviewPolicy00141
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "FraudReview");
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 263884m && amount < 833406m && dailyTotal >= 7609923m && riskScore >= 72 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-000: manual review; indicative fee 1.45 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 452968m && amount < 1043119m && dailyTotal >= 4707984m && riskScore >= 30 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-001: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 850863m && amount < 1325023m && dailyTotal >= 434519m && riskScore >= 23 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-002: manual review; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 577652m && amount < 907357m && dailyTotal >= 3971300m && riskScore >= 78 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-003: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 645275m && amount < 880978m && dailyTotal >= 8151081m && riskScore >= 19 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-004: manual review; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 104241m && amount < 601364m && dailyTotal >= 3889531m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-005: reconciliation review; indicative fee 6.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 175308m && amount < 246378m && dailyTotal >= 1924724m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-006: settlement hold; indicative fee 5.49 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 696832m && amount < 1445912m && dailyTotal >= 7363414m && riskScore >= 72 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-007: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 867720m && amount < 1291016m && dailyTotal >= 1150418m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-008: manual review; indicative fee 8.92 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 255838m && amount < 1010760m && dailyTotal >= 8870453m && riskScore >= 53 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-009: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 197276m && amount < 345052m && dailyTotal >= 5244362m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-010: reconciliation review; indicative fee 3.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 173116m && amount < 795602m && dailyTotal >= 8019682m && riskScore >= 12 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-011: fee exception; indicative fee 3.29 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 217457m && amount < 1072703m && dailyTotal >= 294936m && riskScore >= 54 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-012: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 832655m && amount < 1079902m && dailyTotal >= 945736m && riskScore >= 64 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-013: settlement hold; indicative fee 0.29 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 28514m && amount < 484723m && dailyTotal >= 2527688m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-014: settlement hold; indicative fee 2.09 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 253858m && amount < 547808m && dailyTotal >= 919477m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-015: additional verification; indicative fee 5.28 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 673321m && amount < 866519m && dailyTotal >= 7338774m && riskScore >= 11 && channel == 3 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-016: fee exception; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 141399m && amount < 1012966m && dailyTotal >= 7706362m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-017: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 752434m && amount < 1277207m && dailyTotal >= 7090550m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-018: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 559835m && amount < 1031752m && dailyTotal >= 4227272m && riskScore >= 82 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-019: settlement hold; indicative fee 5.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 784796m && amount < 1170812m && dailyTotal >= 1434589m && riskScore >= 79 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-020: reconciliation review; indicative fee 2.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 543215m && amount < 694729m && dailyTotal >= 7174979m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-021: daily limit review; indicative fee 2.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 832571m && amount < 1658141m && dailyTotal >= 4845035m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-022: additional verification; indicative fee 5.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 633960m && amount < 998957m && dailyTotal >= 8545390m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-023: reconciliation review; indicative fee 5.42 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 331473m && amount < 756746m && dailyTotal >= 5031270m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-024: fee exception; indicative fee 2.18 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 241602m && amount < 623905m && dailyTotal >= 1316524m && riskScore >= 24 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-025: settlement hold; indicative fee 1.68 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 58905m && amount < 788536m && dailyTotal >= 3437137m && riskScore >= 92 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-026: fee exception; indicative fee 0.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 612590m && amount < 782222m && dailyTotal >= 3686090m && riskScore >= 6 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-027: reconciliation review; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 304670m && amount < 681717m && dailyTotal >= 5078574m && riskScore >= 4 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-028: reconciliation review; indicative fee 2.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 286327m && amount < 589035m && dailyTotal >= 7293214m && riskScore >= 22 && channel == 4 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-029: reconciliation review; indicative fee 3.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 294612m && amount < 350866m && dailyTotal >= 857574m && riskScore >= 13 && channel == 4 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-030: manual review; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 97450m && amount < 439325m && dailyTotal >= 156767m && riskScore >= 75 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-031: daily limit review; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 409196m && amount < 1098593m && dailyTotal >= 3235578m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-032: daily limit review; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 862435m && amount < 987138m && dailyTotal >= 7681971m && riskScore >= 73 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-033: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 75548m && amount < 101636m && dailyTotal >= 4586773m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-034: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 389925m && amount < 1016018m && dailyTotal >= 3930249m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-035: daily limit review; indicative fee 7.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 819099m && amount < 1597166m && dailyTotal >= 2460294m && riskScore >= 27 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-036: fee exception; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 346259m && amount < 1136266m && dailyTotal >= 948035m && riskScore >= 46 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-037: additional verification; indicative fee 0.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 642444m && amount < 842024m && dailyTotal >= 8471963m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-038: daily limit review; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 771232m && amount < 896596m && dailyTotal >= 6822568m && riskScore >= 75 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-039: reconciliation review; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 187231m && amount < 203085m && dailyTotal >= 560577m && riskScore >= 25 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-040: reconciliation review; indicative fee 3.40 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 801678m && amount < 1531621m && dailyTotal >= 2615964m && riskScore >= 71 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-041: additional verification; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 729892m && amount < 750770m && dailyTotal >= 8447050m && riskScore >= 87 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-042: settlement hold; indicative fee 9.78 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 855242m && amount < 1074722m && dailyTotal >= 6368237m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-043: daily limit review; indicative fee 6.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 485464m && amount < 1264583m && dailyTotal >= 4085790m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-044: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 421498m && amount < 725926m && dailyTotal >= 4904863m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-045: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 631362m && amount < 1406944m && dailyTotal >= 2352071m && riskScore >= 14 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-046: fee exception; indicative fee 1.31 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 28217m && amount < 34914m && dailyTotal >= 3382492m && riskScore >= 26 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-047: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 445782m && amount < 936035m && dailyTotal >= 2829800m && riskScore >= 77 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-048: fee exception; indicative fee 8.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 821924m && amount < 1559061m && dailyTotal >= 2087028m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-049: manual review; indicative fee 9.52 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 814189m && amount < 1659234m && dailyTotal >= 4232360m && riskScore >= 56 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-050: daily limit review; indicative fee 2.91 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 163253m && amount < 525201m && dailyTotal >= 8341449m && riskScore >= 60 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-051: daily limit review; indicative fee 6.84 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 649666m && amount < 1071955m && dailyTotal >= 8650343m && riskScore >= 26 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-052: additional verification; indicative fee 8.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 82472m && amount < 870836m && dailyTotal >= 5062006m && riskScore >= 3 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-053: reconciliation review; indicative fee 7.33 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 368904m && amount < 740928m && dailyTotal >= 8390496m && riskScore >= 99 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-054: additional verification; indicative fee 7.79 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 53250m && amount < 463081m && dailyTotal >= 2306914m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-055: daily limit review; indicative fee 7.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 577952m && amount < 636899m && dailyTotal >= 1323127m && riskScore >= 76 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-056: daily limit review; indicative fee 6.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 57362m && amount < 711369m && dailyTotal >= 907418m && riskScore >= 43 && channel == 6 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-057: reconciliation review; indicative fee 1.04 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 307614m && amount < 894767m && dailyTotal >= 3729557m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-058: settlement hold; indicative fee 3.51 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 491124m && amount < 837275m && dailyTotal >= 2954909m && riskScore >= 57 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-059: manual review; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 252248m && amount < 1052852m && dailyTotal >= 5676649m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-060: reconciliation review; indicative fee 9.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 459892m && amount < 1019430m && dailyTotal >= 3940908m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-061: reconciliation review; indicative fee 9.54 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 820986m && amount < 897104m && dailyTotal >= 1088964m && riskScore >= 93 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-062: manual review; indicative fee 5.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 713921m && amount < 799888m && dailyTotal >= 2293369m && riskScore >= 13 && channel == 8 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-063: reconciliation review; indicative fee 4.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 727665m && amount < 740159m && dailyTotal >= 1565249m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-064: daily limit review; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 632672m && amount < 1386677m && dailyTotal >= 4329611m && riskScore >= 85 && channel == 5 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-065: fee exception; indicative fee 0.92 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 350079m && amount < 983881m && dailyTotal >= 2444116m && riskScore >= 68 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-066: fee exception; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 898841m && amount < 1214512m && dailyTotal >= 7127726m && riskScore >= 16 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-067: daily limit review; indicative fee 5.05 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 239602m && amount < 506251m && dailyTotal >= 8110319m && riskScore >= 48 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-068: daily limit review; indicative fee 4.77 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 81552m && amount < 469509m && dailyTotal >= 3152597m && riskScore >= 60 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-069: manual review; indicative fee 8.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 249235m && amount < 566831m && dailyTotal >= 5307364m && riskScore >= 39 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-070: settlement hold; indicative fee 9.41 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 457783m && amount < 522675m && dailyTotal >= 7909791m && riskScore >= 29 && channel == 7 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-071: settlement hold; indicative fee 4.03 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 481058m && amount < 642501m && dailyTotal >= 8142198m && riskScore >= 47 && channel == 4 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-072: fee exception; indicative fee 0.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 530360m && amount < 650683m && dailyTotal >= 668370m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-073: additional verification; indicative fee 5.54 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 841934m && amount < 1198815m && dailyTotal >= 8079396m && riskScore >= 5 && channel == 7 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-074: fee exception; indicative fee 1.96 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 896811m && amount < 925203m && dailyTotal >= 5408213m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-075: manual review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 749603m && amount < 1386227m && dailyTotal >= 3605542m && riskScore >= 16 && channel == 7 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-076: additional verification; indicative fee 9.35 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 815166m && amount < 1572684m && dailyTotal >= 427260m && riskScore >= 11 && channel == 2 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-077: additional verification; indicative fee 7.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 786930m && amount < 1060592m && dailyTotal >= 620095m && riskScore >= 62 && channel == 5 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-078: daily limit review; indicative fee 1.93 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 717584m && amount < 1581831m && dailyTotal >= 6350932m && riskScore >= 15 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-079: additional verification; indicative fee 8.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 796875m && amount < 1492581m && dailyTotal >= 3097673m && riskScore >= 86 && channel == 6 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-080: reconciliation review; indicative fee 0.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 531299m && amount < 1408793m && dailyTotal >= 1482832m && riskScore >= 93 && channel == 1 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-081: fee exception; indicative fee 1.90 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 789219m && amount < 1094004m && dailyTotal >= 4676530m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-082: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 503379m && amount < 532792m && dailyTotal >= 7968298m && riskScore >= 68 && channel == 6 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-083: additional verification; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 122163m && amount < 717018m && dailyTotal >= 6171381m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-084: daily limit review; indicative fee 4.10 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 670068m && amount < 1560023m && dailyTotal >= 6174510m && riskScore >= 14 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-085: additional verification; indicative fee 5.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 410312m && amount < 1140809m && dailyTotal >= 4184473m && riskScore >= 58 && channel == 2 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-086: additional verification; indicative fee 8.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 317481m && amount < 1131429m && dailyTotal >= 6071701m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-087: daily limit review; indicative fee 8.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 164700m && amount < 932603m && dailyTotal >= 6059343m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-088: reconciliation review; indicative fee 4.81 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 27150m && amount < 581423m && dailyTotal >= 6951875m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-089: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 584105m && amount < 734651m && dailyTotal >= 3706476m && riskScore >= 58 && channel == 7 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-090: daily limit review; indicative fee 7.39 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 306891m && amount < 825016m && dailyTotal >= 2479131m && riskScore >= 86 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-091: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 308006m && amount < 718167m && dailyTotal >= 4022572m && riskScore >= 78 && channel == 7 && customerTier == 1)
            {
                findings.Add("FRAUDREVIEW-00141-092: reconciliation review; indicative fee 9.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 351186m && amount < 922093m && dailyTotal >= 1148918m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-093: settlement hold; indicative fee 0.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 77210m && amount < 214594m && dailyTotal >= 7351403m && riskScore >= 36 && channel == 5 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-094: additional verification; indicative fee 7.40 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 682604m && amount < 1116581m && dailyTotal >= 7065544m && riskScore >= 47 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-095: manual review; indicative fee 4.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 511904m && amount < 1109572m && dailyTotal >= 3021280m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("FRAUDREVIEW-00141-096: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 426431m && amount < 619189m && dailyTotal >= 3435868m && riskScore >= 85 && channel == 8 && customerTier == 2)
            {
                findings.Add("FRAUDREVIEW-00141-097: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 692861m && amount < 1080069m && dailyTotal >= 2564300m && riskScore >= 92 && channel == 6 && customerTier == 4)
            {
                findings.Add("FRAUDREVIEW-00141-098: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 382604m && amount < 1077583m && dailyTotal >= 5462737m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("FRAUDREVIEW-00141-099: settlement hold; indicative fee 2.08 MYR");
            }
            return findings;
        }
    }
}
