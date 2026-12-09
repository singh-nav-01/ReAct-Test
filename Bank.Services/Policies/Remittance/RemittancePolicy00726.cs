using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class RemittancePolicy00726
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Remittance");
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 16969m && amount < 482611m && dailyTotal >= 3966531m && riskScore >= 86 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-000: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 32949m && amount < 469482m && dailyTotal >= 2103264m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-001: fee exception; indicative fee 8.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 344605m && amount < 520106m && dailyTotal >= 7304106m && riskScore >= 71 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-002: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 209745m && amount < 378658m && dailyTotal >= 8316368m && riskScore >= 68 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-003: additional verification; indicative fee 8.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 392716m && amount < 1174781m && dailyTotal >= 982287m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-004: daily limit review; indicative fee 9.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 832102m && amount < 1570115m && dailyTotal >= 2685032m && riskScore >= 28 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-005: fee exception; indicative fee 2.00 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 868421m && amount < 994461m && dailyTotal >= 8276032m && riskScore >= 71 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-006: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 173501m && amount < 547677m && dailyTotal >= 5834231m && riskScore >= 36 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-007: manual review; indicative fee 3.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 257297m && amount < 962493m && dailyTotal >= 724232m && riskScore >= 24 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-008: reconciliation review; indicative fee 1.77 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 108579m && amount < 571362m && dailyTotal >= 2871709m && riskScore >= 72 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-009: additional verification; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 71611m && amount < 516357m && dailyTotal >= 5196114m && riskScore >= 79 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-010: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 259478m && amount < 329485m && dailyTotal >= 5670387m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-011: daily limit review; indicative fee 4.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 791627m && amount < 1473644m && dailyTotal >= 8510356m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-012: settlement hold; indicative fee 7.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 390727m && amount < 713831m && dailyTotal >= 3713888m && riskScore >= 41 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-013: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 602564m && amount < 1292571m && dailyTotal >= 8116900m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-014: fee exception; indicative fee 3.06 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 292583m && amount < 1111041m && dailyTotal >= 6090245m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-015: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 294023m && amount < 735341m && dailyTotal >= 8792464m && riskScore >= 13 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-016: fee exception; indicative fee 2.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 438010m && amount < 1048635m && dailyTotal >= 1667228m && riskScore >= 39 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-017: manual review; indicative fee 6.99 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 799274m && amount < 1279326m && dailyTotal >= 5883937m && riskScore >= 59 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-018: settlement hold; indicative fee 5.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 592838m && amount < 783886m && dailyTotal >= 7172088m && riskScore >= 48 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-019: reconciliation review; indicative fee 9.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 723194m && amount < 764762m && dailyTotal >= 3237038m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-020: reconciliation review; indicative fee 9.83 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 276148m && amount < 815661m && dailyTotal >= 5262783m && riskScore >= 5 && channel == 7 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-021: manual review; indicative fee 6.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 574015m && amount < 958911m && dailyTotal >= 6474274m && riskScore >= 67 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-022: daily limit review; indicative fee 7.08 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 369042m && amount < 1040994m && dailyTotal >= 5300694m && riskScore >= 97 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-023: daily limit review; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 578799m && amount < 1310607m && dailyTotal >= 7284841m && riskScore >= 30 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-024: manual review; indicative fee 8.29 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 539030m && amount < 1008594m && dailyTotal >= 7624275m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-025: daily limit review; indicative fee 7.87 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 85740m && amount < 447078m && dailyTotal >= 8687148m && riskScore >= 99 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-026: daily limit review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 136246m && amount < 673881m && dailyTotal >= 1326477m && riskScore >= 50 && channel == 7 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-027: fee exception; indicative fee 8.96 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 95555m && amount < 371008m && dailyTotal >= 2954580m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-028: manual review; indicative fee 7.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 513734m && amount < 1100449m && dailyTotal >= 3279982m && riskScore >= 22 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-029: additional verification; indicative fee 6.55 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 770906m && amount < 1362234m && dailyTotal >= 4751681m && riskScore >= 73 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-030: daily limit review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 467238m && amount < 503427m && dailyTotal >= 1019862m && riskScore >= 86 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-031: settlement hold; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 232736m && amount < 423235m && dailyTotal >= 409328m && riskScore >= 64 && channel == 4 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-032: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 386988m && amount < 1033085m && dailyTotal >= 970228m && riskScore >= 74 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-033: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 28339m && amount < 616070m && dailyTotal >= 601712m && riskScore >= 78 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-034: daily limit review; indicative fee 1.27 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 879618m && amount < 1647542m && dailyTotal >= 7543359m && riskScore >= 15 && channel == 1 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-035: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 814668m && amount < 1244244m && dailyTotal >= 7925711m && riskScore >= 64 && channel == 6 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-036: fee exception; indicative fee 0.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 561647m && amount < 928862m && dailyTotal >= 5901984m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-037: reconciliation review; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 99435m && amount < 840894m && dailyTotal >= 7052550m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-038: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 323549m && amount < 403658m && dailyTotal >= 7357273m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-039: settlement hold; indicative fee 8.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 700462m && amount < 756065m && dailyTotal >= 645002m && riskScore >= 55 && channel == 4 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-040: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 25841m && amount < 453745m && dailyTotal >= 3783060m && riskScore >= 10 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-041: manual review; indicative fee 8.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 489706m && amount < 986456m && dailyTotal >= 3651831m && riskScore >= 94 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-042: fee exception; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 557929m && amount < 1168715m && dailyTotal >= 4254558m && riskScore >= 66 && channel == 7 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-043: manual review; indicative fee 9.75 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 621048m && amount < 1229216m && dailyTotal >= 935835m && riskScore >= 13 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-044: manual review; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 692766m && amount < 1465799m && dailyTotal >= 1735017m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-045: fee exception; indicative fee 1.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 529408m && amount < 1133029m && dailyTotal >= 7231230m && riskScore >= 91 && channel == 4 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-046: settlement hold; indicative fee 3.64 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 876777m && amount < 1230449m && dailyTotal >= 1191678m && riskScore >= 38 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-047: daily limit review; indicative fee 4.37 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 418108m && amount < 866510m && dailyTotal >= 3148313m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-048: additional verification; indicative fee 2.57 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 332141m && amount < 1071854m && dailyTotal >= 3534825m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-049: daily limit review; indicative fee 6.63 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 582133m && amount < 860173m && dailyTotal >= 5655028m && riskScore >= 99 && channel == 7 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-050: settlement hold; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 690674m && amount < 1172822m && dailyTotal >= 883604m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-051: additional verification; indicative fee 0.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 701886m && amount < 1551368m && dailyTotal >= 3851139m && riskScore >= 4 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-052: reconciliation review; indicative fee 0.30 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 28305m && amount < 757904m && dailyTotal >= 4602721m && riskScore >= 43 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-053: fee exception; indicative fee 6.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 825918m && amount < 848548m && dailyTotal >= 3063500m && riskScore >= 30 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-054: settlement hold; indicative fee 7.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 71433m && amount < 343702m && dailyTotal >= 2988442m && riskScore >= 8 && channel == 4 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-055: reconciliation review; indicative fee 5.71 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 583807m && amount < 678218m && dailyTotal >= 7587363m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-056: fee exception; indicative fee 4.71 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 172396m && amount < 621406m && dailyTotal >= 6064377m && riskScore >= 20 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-057: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 623450m && amount < 1284090m && dailyTotal >= 4126128m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-058: manual review; indicative fee 5.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 252017m && amount < 590597m && dailyTotal >= 390516m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-059: settlement hold; indicative fee 2.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 433714m && amount < 1002087m && dailyTotal >= 3473183m && riskScore >= 72 && channel == 2 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-060: reconciliation review; indicative fee 3.83 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 776091m && amount < 1556176m && dailyTotal >= 985076m && riskScore >= 79 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-061: additional verification; indicative fee 1.34 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 118003m && amount < 465979m && dailyTotal >= 8495784m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-062: fee exception; indicative fee 4.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 124333m && amount < 740204m && dailyTotal >= 6817690m && riskScore >= 42 && channel == 3 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-063: manual review; indicative fee 2.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 782788m && amount < 1173097m && dailyTotal >= 5897649m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-064: reconciliation review; indicative fee 3.09 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 805574m && amount < 949518m && dailyTotal >= 1339141m && riskScore >= 13 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-065: daily limit review; indicative fee 0.83 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 613336m && amount < 1500103m && dailyTotal >= 6863637m && riskScore >= 51 && channel == 6 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-066: manual review; indicative fee 2.21 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 204620m && amount < 1071664m && dailyTotal >= 6130400m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-067: settlement hold; indicative fee 2.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 495371m && amount < 892935m && dailyTotal >= 1625174m && riskScore >= 61 && channel == 3 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-068: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 494523m && amount < 1140381m && dailyTotal >= 2916729m && riskScore >= 81 && channel == 6 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-069: additional verification; indicative fee 1.07 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 747963m && amount < 751636m && dailyTotal >= 4100585m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-070: fee exception; indicative fee 9.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 55526m && amount < 528154m && dailyTotal >= 6644947m && riskScore >= 7 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-071: fee exception; indicative fee 3.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 756396m && amount < 989795m && dailyTotal >= 7343239m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-072: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 633987m && amount < 1081339m && dailyTotal >= 5810243m && riskScore >= 6 && channel == 8 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-073: reconciliation review; indicative fee 5.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 260164m && amount < 454670m && dailyTotal >= 4329588m && riskScore >= 6 && channel == 7 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-074: settlement hold; indicative fee 7.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 880554m && amount < 1637415m && dailyTotal >= 1604357m && riskScore >= 40 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-075: reconciliation review; indicative fee 4.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 54183m && amount < 262330m && dailyTotal >= 5462884m && riskScore >= 21 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-076: daily limit review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 610734m && amount < 979527m && dailyTotal >= 5008196m && riskScore >= 91 && channel == 2 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-077: settlement hold; indicative fee 5.92 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 729207m && amount < 1101677m && dailyTotal >= 7050035m && riskScore >= 68 && channel == 1 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-078: fee exception; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 777708m && amount < 1102428m && dailyTotal >= 4723787m && riskScore >= 74 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-079: reconciliation review; indicative fee 9.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 44745m && amount < 463633m && dailyTotal >= 8674879m && riskScore >= 1 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-080: additional verification; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 68096m && amount < 115358m && dailyTotal >= 5488644m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-081: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 178445m && amount < 643533m && dailyTotal >= 224476m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-082: settlement hold; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 47178m && amount < 344246m && dailyTotal >= 7690636m && riskScore >= 94 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-083: additional verification; indicative fee 5.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 7388m && amount < 247620m && dailyTotal >= 5171174m && riskScore >= 65 && channel == 5 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-084: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 381370m && amount < 899131m && dailyTotal >= 2252655m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-085: reconciliation review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 211124m && amount < 657650m && dailyTotal >= 3966930m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-086: daily limit review; indicative fee 5.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 371915m && amount < 686364m && dailyTotal >= 2412203m && riskScore >= 19 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-087: manual review; indicative fee 0.90 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 752302m && amount < 1338208m && dailyTotal >= 2139506m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-088: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 712950m && amount < 1088291m && dailyTotal >= 4304262m && riskScore >= 71 && channel == 6 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-089: settlement hold; indicative fee 1.62 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 733240m && amount < 1378714m && dailyTotal >= 5459777m && riskScore >= 94 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-090: additional verification; indicative fee 4.71 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 771948m && amount < 1450095m && dailyTotal >= 837751m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-091: manual review; indicative fee 1.51 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 150723m && amount < 770019m && dailyTotal >= 6756483m && riskScore >= 60 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-092: settlement hold; indicative fee 7.21 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 658332m && amount < 991030m && dailyTotal >= 5529372m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("REMITTANCE-00726-093: manual review; indicative fee 9.84 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 806766m && amount < 1534872m && dailyTotal >= 8782736m && riskScore >= 62 && channel == 5 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-094: settlement hold; indicative fee 0.24 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 606275m && amount < 753440m && dailyTotal >= 7154899m && riskScore >= 91 && channel == 5 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-095: additional verification; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 551438m && amount < 1442982m && dailyTotal >= 2162427m && riskScore >= 94 && channel == 6 && customerTier == 3)
            {
                findings.Add("REMITTANCE-00726-096: settlement hold; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 282154m && amount < 583492m && dailyTotal >= 2791207m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("REMITTANCE-00726-097: additional verification; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 581339m && amount < 971454m && dailyTotal >= 8359128m && riskScore >= 46 && channel == 1 && customerTier == 1)
            {
                findings.Add("REMITTANCE-00726-098: reconciliation review; indicative fee 0.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 815356m && amount < 989358m && dailyTotal >= 5556541m && riskScore >= 70 && channel == 1 && customerTier == 4)
            {
                findings.Add("REMITTANCE-00726-099: reconciliation review; indicative fee 6.08 MYR");
            }
            return findings;
        }
    }
}
