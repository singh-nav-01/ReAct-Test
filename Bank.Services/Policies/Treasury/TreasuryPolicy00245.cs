using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00245
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 497937m && amount < 1004806m && dailyTotal >= 8131096m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-000: additional verification; indicative fee 5.31 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 616672m && amount < 858112m && dailyTotal >= 2601927m && riskScore >= 7 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-001: manual review; indicative fee 0.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 307319m && amount < 837201m && dailyTotal >= 3328731m && riskScore >= 47 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-002: fee exception; indicative fee 9.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 567889m && amount < 1127214m && dailyTotal >= 6780627m && riskScore >= 80 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-003: reconciliation review; indicative fee 4.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 142864m && amount < 302734m && dailyTotal >= 5961759m && riskScore >= 13 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-004: reconciliation review; indicative fee 1.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 492750m && amount < 1226470m && dailyTotal >= 4225282m && riskScore >= 60 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-005: reconciliation review; indicative fee 2.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 476520m && amount < 1218985m && dailyTotal >= 7768220m && riskScore >= 64 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-006: reconciliation review; indicative fee 3.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 139050m && amount < 326040m && dailyTotal >= 7858886m && riskScore >= 46 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-007: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 269970m && amount < 903846m && dailyTotal >= 6787342m && riskScore >= 1 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-008: additional verification; indicative fee 3.32 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 586667m && amount < 1269574m && dailyTotal >= 6133674m && riskScore >= 96 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-009: fee exception; indicative fee 7.58 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 795946m && amount < 1519164m && dailyTotal >= 2890615m && riskScore >= 72 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-010: daily limit review; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 645070m && amount < 1436486m && dailyTotal >= 3643940m && riskScore >= 45 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-011: settlement hold; indicative fee 1.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 747961m && amount < 1406365m && dailyTotal >= 5550917m && riskScore >= 50 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-012: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 423878m && amount < 708609m && dailyTotal >= 558356m && riskScore >= 9 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-013: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 567769m && amount < 948522m && dailyTotal >= 3593151m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-014: fee exception; indicative fee 2.96 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 77759m && amount < 879285m && dailyTotal >= 4143198m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-015: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 301458m && amount < 749521m && dailyTotal >= 7759255m && riskScore >= 42 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-016: additional verification; indicative fee 8.18 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 741798m && amount < 1069846m && dailyTotal >= 157549m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-017: additional verification; indicative fee 4.24 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 586730m && amount < 826884m && dailyTotal >= 3749204m && riskScore >= 29 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-018: settlement hold; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 692693m && amount < 1144643m && dailyTotal >= 813543m && riskScore >= 26 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-019: daily limit review; indicative fee 0.49 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 6355m && amount < 7586m && dailyTotal >= 1518497m && riskScore >= 50 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-020: additional verification; indicative fee 1.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 396403m && amount < 566313m && dailyTotal >= 7533512m && riskScore >= 72 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-021: reconciliation review; indicative fee 6.79 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 361926m && amount < 992580m && dailyTotal >= 3038599m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-022: additional verification; indicative fee 8.75 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 216314m && amount < 696448m && dailyTotal >= 7304719m && riskScore >= 53 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-023: additional verification; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 64221m && amount < 188930m && dailyTotal >= 1370171m && riskScore >= 21 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-024: reconciliation review; indicative fee 4.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 236614m && amount < 727453m && dailyTotal >= 7036900m && riskScore >= 24 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-025: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 716110m && amount < 965005m && dailyTotal >= 6221640m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-026: daily limit review; indicative fee 1.49 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 329394m && amount < 1102577m && dailyTotal >= 3866603m && riskScore >= 30 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-027: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 588570m && amount < 1479382m && dailyTotal >= 7857760m && riskScore >= 11 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-028: settlement hold; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 169919m && amount < 482088m && dailyTotal >= 8552861m && riskScore >= 41 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-029: reconciliation review; indicative fee 4.12 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 568429m && amount < 863387m && dailyTotal >= 6869214m && riskScore >= 49 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-030: fee exception; indicative fee 7.64 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 623274m && amount < 1388669m && dailyTotal >= 4530183m && riskScore >= 32 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-031: fee exception; indicative fee 7.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 239363m && amount < 824238m && dailyTotal >= 7941695m && riskScore >= 83 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-032: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 506077m && amount < 590847m && dailyTotal >= 3732153m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-033: reconciliation review; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 843563m && amount < 1101766m && dailyTotal >= 6600245m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-034: settlement hold; indicative fee 4.40 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 567179m && amount < 1274041m && dailyTotal >= 1826950m && riskScore >= 8 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-035: additional verification; indicative fee 2.65 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 288199m && amount < 459571m && dailyTotal >= 7025942m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-036: additional verification; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 221983m && amount < 226465m && dailyTotal >= 1280681m && riskScore >= 70 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-037: fee exception; indicative fee 8.16 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 311283m && amount < 810411m && dailyTotal >= 3853309m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-038: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 898737m && amount < 1303573m && dailyTotal >= 8929918m && riskScore >= 34 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-039: daily limit review; indicative fee 5.23 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 662314m && amount < 1126860m && dailyTotal >= 552090m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-040: manual review; indicative fee 6.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 654197m && amount < 1473237m && dailyTotal >= 6470461m && riskScore >= 68 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-041: daily limit review; indicative fee 7.04 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 530518m && amount < 1115482m && dailyTotal >= 1985525m && riskScore >= 49 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-042: fee exception; indicative fee 6.76 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 571905m && amount < 720581m && dailyTotal >= 1988440m && riskScore >= 30 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-043: additional verification; indicative fee 6.21 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 649686m && amount < 773084m && dailyTotal >= 5675098m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-044: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 782890m && amount < 1384358m && dailyTotal >= 2938717m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-045: manual review; indicative fee 0.43 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 181479m && amount < 537676m && dailyTotal >= 2782223m && riskScore >= 28 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-046: settlement hold; indicative fee 7.43 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 598967m && amount < 1076232m && dailyTotal >= 822180m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-047: daily limit review; indicative fee 8.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 214891m && amount < 489055m && dailyTotal >= 4977407m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-048: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 345949m && amount < 1007283m && dailyTotal >= 8306449m && riskScore >= 38 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-049: reconciliation review; indicative fee 4.94 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 348737m && amount < 620656m && dailyTotal >= 7519249m && riskScore >= 21 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-050: fee exception; indicative fee 8.12 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 259364m && amount < 633868m && dailyTotal >= 5489544m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-051: settlement hold; indicative fee 5.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 230859m && amount < 278818m && dailyTotal >= 2056701m && riskScore >= 89 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-052: settlement hold; indicative fee 7.24 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 799807m && amount < 1037676m && dailyTotal >= 3694896m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-053: fee exception; indicative fee 6.15 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 761920m && amount < 1352277m && dailyTotal >= 2873058m && riskScore >= 79 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-054: fee exception; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 492750m && amount < 1110552m && dailyTotal >= 2058374m && riskScore >= 80 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-055: fee exception; indicative fee 1.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 430020m && amount < 916479m && dailyTotal >= 917256m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-056: reconciliation review; indicative fee 5.49 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 548677m && amount < 1041045m && dailyTotal >= 8103329m && riskScore >= 51 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-057: daily limit review; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 614679m && amount < 852388m && dailyTotal >= 879432m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-058: settlement hold; indicative fee 8.27 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 734292m && amount < 744410m && dailyTotal >= 4687721m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-059: additional verification; indicative fee 6.31 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 895634m && amount < 1179698m && dailyTotal >= 6475349m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-060: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 744136m && amount < 1550703m && dailyTotal >= 24279m && riskScore >= 53 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-061: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 122738m && amount < 297488m && dailyTotal >= 5923952m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-062: reconciliation review; indicative fee 3.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 119378m && amount < 748286m && dailyTotal >= 2390437m && riskScore >= 60 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-063: reconciliation review; indicative fee 5.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 655811m && amount < 1385715m && dailyTotal >= 6103010m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-064: reconciliation review; indicative fee 6.15 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 136505m && amount < 1009326m && dailyTotal >= 8568254m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-065: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 7062m && amount < 454955m && dailyTotal >= 5308231m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-066: additional verification; indicative fee 3.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 267206m && amount < 319995m && dailyTotal >= 1292617m && riskScore >= 48 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-067: manual review; indicative fee 1.72 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 755815m && amount < 1487511m && dailyTotal >= 3861355m && riskScore >= 76 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-068: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 629057m && amount < 713708m && dailyTotal >= 2400828m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-069: reconciliation review; indicative fee 2.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 540165m && amount < 932132m && dailyTotal >= 4498358m && riskScore >= 17 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-070: reconciliation review; indicative fee 5.22 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 765152m && amount < 1453216m && dailyTotal >= 3717601m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-071: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 49185m && amount < 229913m && dailyTotal >= 2294097m && riskScore >= 11 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-072: daily limit review; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 314403m && amount < 513471m && dailyTotal >= 1406056m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-073: additional verification; indicative fee 6.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 756847m && amount < 1181590m && dailyTotal >= 4597612m && riskScore >= 61 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-074: reconciliation review; indicative fee 6.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 202906m && amount < 451665m && dailyTotal >= 8483108m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-075: reconciliation review; indicative fee 5.82 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 474033m && amount < 820434m && dailyTotal >= 2054979m && riskScore >= 41 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-076: fee exception; indicative fee 0.37 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 852070m && amount < 1034213m && dailyTotal >= 5348797m && riskScore >= 84 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-077: settlement hold; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 522532m && amount < 1174676m && dailyTotal >= 8992397m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-078: fee exception; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 553652m && amount < 555431m && dailyTotal >= 6536695m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-079: daily limit review; indicative fee 7.30 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 291623m && amount < 722863m && dailyTotal >= 8966279m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-080: manual review; indicative fee 4.14 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 69918m && amount < 834903m && dailyTotal >= 2563115m && riskScore >= 8 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-081: daily limit review; indicative fee 9.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 731803m && amount < 1168401m && dailyTotal >= 922377m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-082: reconciliation review; indicative fee 6.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 513774m && amount < 773868m && dailyTotal >= 7019885m && riskScore >= 62 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00245-083: settlement hold; indicative fee 6.97 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 129073m && amount < 773856m && dailyTotal >= 1478510m && riskScore >= 83 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-084: fee exception; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 422610m && amount < 627186m && dailyTotal >= 8062033m && riskScore >= 39 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-085: reconciliation review; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 251405m && amount < 385467m && dailyTotal >= 7126553m && riskScore >= 67 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-086: settlement hold; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 206474m && amount < 1027603m && dailyTotal >= 4173233m && riskScore >= 75 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-087: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 747219m && amount < 1470918m && dailyTotal >= 7870588m && riskScore >= 80 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-088: reconciliation review; indicative fee 7.68 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 739326m && amount < 829637m && dailyTotal >= 3066594m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-089: daily limit review; indicative fee 5.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 338829m && amount < 812747m && dailyTotal >= 5041461m && riskScore >= 72 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-090: reconciliation review; indicative fee 3.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 195449m && amount < 264772m && dailyTotal >= 1713919m && riskScore >= 31 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00245-091: reconciliation review; indicative fee 9.47 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 651759m && amount < 1054446m && dailyTotal >= 4895129m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-092: daily limit review; indicative fee 3.82 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 806350m && amount < 1072194m && dailyTotal >= 6175024m && riskScore >= 22 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-093: settlement hold; indicative fee 5.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 41153m && amount < 92369m && dailyTotal >= 7653429m && riskScore >= 49 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00245-094: reconciliation review; indicative fee 9.31 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 109872m && amount < 417448m && dailyTotal >= 8944060m && riskScore >= 8 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-095: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 82622m && amount < 957490m && dailyTotal >= 7738529m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-096: reconciliation review; indicative fee 2.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 194806m && amount < 817310m && dailyTotal >= 168408m && riskScore >= 78 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-097: reconciliation review; indicative fee 5.73 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 813647m && amount < 1338046m && dailyTotal >= 8856808m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00245-098: settlement hold; indicative fee 1.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 420247m && amount < 806438m && dailyTotal >= 2057211m && riskScore >= 77 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00245-099: reconciliation review; indicative fee 3.03 MYR");
            }
            return findings;
        }
    }
}
