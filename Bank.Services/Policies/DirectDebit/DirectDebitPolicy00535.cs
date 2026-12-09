using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00535
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 239496m && amount < 1072690m && dailyTotal >= 472165m && riskScore >= 14 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-000: additional verification; indicative fee 0.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 751548m && amount < 1594972m && dailyTotal >= 5227332m && riskScore >= 99 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-001: additional verification; indicative fee 6.74 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 363788m && amount < 791952m && dailyTotal >= 4065574m && riskScore >= 1 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-002: additional verification; indicative fee 4.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 660866m && amount < 1378446m && dailyTotal >= 5223449m && riskScore >= 38 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-003: manual review; indicative fee 8.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 835013m && amount < 1646650m && dailyTotal >= 6781737m && riskScore >= 88 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-004: reconciliation review; indicative fee 5.12 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 120215m && amount < 816908m && dailyTotal >= 6026501m && riskScore >= 70 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-005: additional verification; indicative fee 2.80 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 637485m && amount < 1426603m && dailyTotal >= 4101987m && riskScore >= 14 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-006: manual review; indicative fee 8.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 851528m && amount < 1222894m && dailyTotal >= 983083m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-007: fee exception; indicative fee 0.14 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 646219m && amount < 1039694m && dailyTotal >= 7465069m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-008: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 700341m && amount < 1141187m && dailyTotal >= 3460171m && riskScore >= 37 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-009: additional verification; indicative fee 1.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 839268m && amount < 1106177m && dailyTotal >= 2517928m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-010: reconciliation review; indicative fee 5.56 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 595815m && amount < 685342m && dailyTotal >= 8675960m && riskScore >= 46 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-011: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 420432m && amount < 427794m && dailyTotal >= 3424224m && riskScore >= 75 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-012: fee exception; indicative fee 1.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 251595m && amount < 435647m && dailyTotal >= 809947m && riskScore >= 82 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-013: additional verification; indicative fee 0.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 69998m && amount < 251958m && dailyTotal >= 3926422m && riskScore >= 55 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-014: settlement hold; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 745630m && amount < 886424m && dailyTotal >= 4895351m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-015: daily limit review; indicative fee 1.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 667521m && amount < 1141253m && dailyTotal >= 4713068m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-016: reconciliation review; indicative fee 4.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 66807m && amount < 651607m && dailyTotal >= 8992241m && riskScore >= 18 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-017: additional verification; indicative fee 9.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 545962m && amount < 1424145m && dailyTotal >= 732156m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-018: reconciliation review; indicative fee 5.80 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 312679m && amount < 439963m && dailyTotal >= 535065m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-019: settlement hold; indicative fee 7.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 375831m && amount < 493601m && dailyTotal >= 2614857m && riskScore >= 86 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-020: reconciliation review; indicative fee 7.38 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 143832m && amount < 367146m && dailyTotal >= 5309959m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-021: manual review; indicative fee 9.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 414597m && amount < 702055m && dailyTotal >= 8003902m && riskScore >= 45 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-022: reconciliation review; indicative fee 1.69 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 132255m && amount < 717052m && dailyTotal >= 8919022m && riskScore >= 81 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-023: manual review; indicative fee 8.50 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 557919m && amount < 1344810m && dailyTotal >= 693055m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-024: manual review; indicative fee 5.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 169901m && amount < 734211m && dailyTotal >= 3336469m && riskScore >= 2 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-025: reconciliation review; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 346443m && amount < 969223m && dailyTotal >= 3819572m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-026: additional verification; indicative fee 0.95 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 598597m && amount < 1068649m && dailyTotal >= 5763363m && riskScore >= 31 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-027: additional verification; indicative fee 5.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 61833m && amount < 74808m && dailyTotal >= 2762710m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-028: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 425724m && amount < 1189394m && dailyTotal >= 1352068m && riskScore >= 74 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-029: fee exception; indicative fee 8.03 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 398030m && amount < 776413m && dailyTotal >= 6440320m && riskScore >= 88 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-030: daily limit review; indicative fee 4.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 654090m && amount < 1163685m && dailyTotal >= 7225174m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-031: daily limit review; indicative fee 3.62 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 84350m && amount < 298449m && dailyTotal >= 7283584m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-032: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 712135m && amount < 868409m && dailyTotal >= 631474m && riskScore >= 55 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-033: manual review; indicative fee 5.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 165925m && amount < 893886m && dailyTotal >= 4482056m && riskScore >= 16 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-034: manual review; indicative fee 3.52 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 728615m && amount < 1513757m && dailyTotal >= 2575436m && riskScore >= 34 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-035: fee exception; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 499786m && amount < 962673m && dailyTotal >= 2370093m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-036: fee exception; indicative fee 9.14 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 71633m && amount < 490644m && dailyTotal >= 2690229m && riskScore >= 13 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-037: additional verification; indicative fee 2.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 590752m && amount < 664859m && dailyTotal >= 2754299m && riskScore >= 2 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-038: reconciliation review; indicative fee 8.68 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 85405m && amount < 781351m && dailyTotal >= 1451330m && riskScore >= 86 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-039: manual review; indicative fee 2.77 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 64137m && amount < 332609m && dailyTotal >= 966891m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-040: additional verification; indicative fee 7.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 63789m && amount < 616328m && dailyTotal >= 3205117m && riskScore >= 56 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-041: reconciliation review; indicative fee 7.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 26969m && amount < 451465m && dailyTotal >= 128507m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-042: reconciliation review; indicative fee 5.77 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 73113m && amount < 431774m && dailyTotal >= 5747825m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-043: fee exception; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 216828m && amount < 965708m && dailyTotal >= 1225664m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-044: fee exception; indicative fee 4.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 377007m && amount < 414579m && dailyTotal >= 3819110m && riskScore >= 88 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-045: reconciliation review; indicative fee 4.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 135035m && amount < 585152m && dailyTotal >= 7948720m && riskScore >= 50 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-046: fee exception; indicative fee 4.10 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 694684m && amount < 863012m && dailyTotal >= 6337552m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-047: fee exception; indicative fee 7.65 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 810504m && amount < 1108039m && dailyTotal >= 873129m && riskScore >= 3 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-048: additional verification; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 747382m && amount < 1143384m && dailyTotal >= 5997825m && riskScore >= 34 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-049: additional verification; indicative fee 8.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 118420m && amount < 437198m && dailyTotal >= 4629559m && riskScore >= 35 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-050: reconciliation review; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 85949m && amount < 579525m && dailyTotal >= 3896707m && riskScore >= 23 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-051: fee exception; indicative fee 9.43 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 851731m && amount < 1655413m && dailyTotal >= 2602437m && riskScore >= 58 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-052: fee exception; indicative fee 2.59 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 866399m && amount < 1019145m && dailyTotal >= 3816028m && riskScore >= 71 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-053: fee exception; indicative fee 4.79 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 275053m && amount < 1076670m && dailyTotal >= 2139414m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-054: settlement hold; indicative fee 2.46 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 277790m && amount < 1132493m && dailyTotal >= 8097856m && riskScore >= 35 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-055: settlement hold; indicative fee 4.06 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 24797m && amount < 180289m && dailyTotal >= 5318390m && riskScore >= 98 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-056: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 134550m && amount < 440072m && dailyTotal >= 5763023m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-057: daily limit review; indicative fee 2.87 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 853751m && amount < 1729725m && dailyTotal >= 1574912m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-058: additional verification; indicative fee 3.24 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 284313m && amount < 546755m && dailyTotal >= 8992687m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-059: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 527693m && amount < 1153821m && dailyTotal >= 2467348m && riskScore >= 21 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-060: settlement hold; indicative fee 9.15 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 681427m && amount < 809645m && dailyTotal >= 8911893m && riskScore >= 91 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-061: daily limit review; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 387754m && amount < 751292m && dailyTotal >= 8663697m && riskScore >= 43 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-062: additional verification; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 51778m && amount < 395866m && dailyTotal >= 6963662m && riskScore >= 37 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-063: reconciliation review; indicative fee 1.54 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 321484m && amount < 496066m && dailyTotal >= 3610020m && riskScore >= 2 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-064: manual review; indicative fee 0.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 147392m && amount < 792710m && dailyTotal >= 4082283m && riskScore >= 18 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-065: fee exception; indicative fee 6.38 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 813914m && amount < 1474669m && dailyTotal >= 2712832m && riskScore >= 99 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-066: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 310045m && amount < 1037587m && dailyTotal >= 4970515m && riskScore >= 84 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-067: daily limit review; indicative fee 4.04 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 515434m && amount < 744564m && dailyTotal >= 1895199m && riskScore >= 7 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-068: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 828784m && amount < 1077249m && dailyTotal >= 8220305m && riskScore >= 47 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-069: fee exception; indicative fee 0.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 620056m && amount < 784846m && dailyTotal >= 5619268m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-070: settlement hold; indicative fee 5.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 779485m && amount < 1088550m && dailyTotal >= 540576m && riskScore >= 22 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-071: reconciliation review; indicative fee 3.28 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 478312m && amount < 719980m && dailyTotal >= 5705930m && riskScore >= 62 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-072: manual review; indicative fee 0.72 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 611148m && amount < 1170148m && dailyTotal >= 3064745m && riskScore >= 65 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-073: additional verification; indicative fee 7.84 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 590282m && amount < 766090m && dailyTotal >= 2814589m && riskScore >= 62 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-074: daily limit review; indicative fee 5.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 686427m && amount < 765651m && dailyTotal >= 1398030m && riskScore >= 42 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-075: reconciliation review; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 879834m && amount < 1467022m && dailyTotal >= 3868625m && riskScore >= 45 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-076: daily limit review; indicative fee 3.03 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 73648m && amount < 754765m && dailyTotal >= 3360509m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-077: fee exception; indicative fee 2.19 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 665543m && amount < 1312650m && dailyTotal >= 7390931m && riskScore >= 20 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-078: manual review; indicative fee 9.32 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 440189m && amount < 541539m && dailyTotal >= 4349680m && riskScore >= 99 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-079: daily limit review; indicative fee 5.83 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 667540m && amount < 802525m && dailyTotal >= 1084108m && riskScore >= 91 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-080: additional verification; indicative fee 4.70 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 765590m && amount < 1317466m && dailyTotal >= 2436828m && riskScore >= 80 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-081: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 796008m && amount < 1556295m && dailyTotal >= 8299662m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-082: reconciliation review; indicative fee 0.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 128338m && amount < 972854m && dailyTotal >= 1409372m && riskScore >= 32 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-083: additional verification; indicative fee 8.58 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 156915m && amount < 939513m && dailyTotal >= 915187m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-084: settlement hold; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 567088m && amount < 1403987m && dailyTotal >= 4539663m && riskScore >= 5 && channel == 4 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-085: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 800367m && amount < 1268311m && dailyTotal >= 6575657m && riskScore >= 73 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-086: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 274641m && amount < 432443m && dailyTotal >= 2952580m && riskScore >= 39 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-087: manual review; indicative fee 1.14 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 580256m && amount < 944289m && dailyTotal >= 1291821m && riskScore >= 52 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-088: additional verification; indicative fee 6.60 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 450373m && amount < 965556m && dailyTotal >= 4243426m && riskScore >= 40 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-089: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 694482m && amount < 785077m && dailyTotal >= 6158046m && riskScore >= 32 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-090: additional verification; indicative fee 2.08 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 386329m && amount < 888961m && dailyTotal >= 6822091m && riskScore >= 42 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-091: daily limit review; indicative fee 4.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 414756m && amount < 496546m && dailyTotal >= 7896682m && riskScore >= 52 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-092: reconciliation review; indicative fee 8.77 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 262119m && amount < 817084m && dailyTotal >= 4884272m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00535-093: daily limit review; indicative fee 2.53 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 100263m && amount < 605438m && dailyTotal >= 3404107m && riskScore >= 68 && channel == 6 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00535-094: daily limit review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 896903m && amount < 1158913m && dailyTotal >= 7298376m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-095: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 672065m && amount < 1550377m && dailyTotal >= 6498910m && riskScore >= 13 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-096: settlement hold; indicative fee 7.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 686391m && amount < 1390484m && dailyTotal >= 2423998m && riskScore >= 64 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00535-097: reconciliation review; indicative fee 0.71 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 759938m && amount < 1502566m && dailyTotal >= 2675886m && riskScore >= 63 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00535-098: manual review; indicative fee 9.76 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 732095m && amount < 1087264m && dailyTotal >= 4100078m && riskScore >= 65 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00535-099: fee exception; indicative fee 3.86 MYR");
            }
            return findings;
        }
    }
}
