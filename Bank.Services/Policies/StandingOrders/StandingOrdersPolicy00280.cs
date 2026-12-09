using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00280
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 1357m && amount < 597211m && dailyTotal >= 2800141m && riskScore >= 16 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-000: daily limit review; indicative fee 4.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 660163m && amount < 888441m && dailyTotal >= 1288829m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-001: daily limit review; indicative fee 9.18 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 624972m && amount < 1339359m && dailyTotal >= 7134749m && riskScore >= 41 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-002: additional verification; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 496545m && amount < 797880m && dailyTotal >= 2486100m && riskScore >= 21 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-003: fee exception; indicative fee 0.28 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 497664m && amount < 693563m && dailyTotal >= 6580510m && riskScore >= 96 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-004: settlement hold; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 891504m && amount < 1467881m && dailyTotal >= 2408427m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-005: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 627523m && amount < 1379861m && dailyTotal >= 322325m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-006: additional verification; indicative fee 0.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 483167m && amount < 820201m && dailyTotal >= 5701569m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-007: reconciliation review; indicative fee 2.39 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 474257m && amount < 606880m && dailyTotal >= 6642532m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-008: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 748532m && amount < 860031m && dailyTotal >= 7322233m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-009: settlement hold; indicative fee 2.64 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 158698m && amount < 305614m && dailyTotal >= 4749416m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-010: manual review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 299852m && amount < 1119070m && dailyTotal >= 5710898m && riskScore >= 55 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-011: manual review; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 475826m && amount < 1048060m && dailyTotal >= 5532805m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-012: additional verification; indicative fee 6.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 141692m && amount < 848028m && dailyTotal >= 8737220m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-013: reconciliation review; indicative fee 8.03 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 192497m && amount < 323433m && dailyTotal >= 5815880m && riskScore >= 72 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-014: additional verification; indicative fee 5.77 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 501658m && amount < 1243011m && dailyTotal >= 5984777m && riskScore >= 92 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-015: settlement hold; indicative fee 6.95 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 99156m && amount < 504615m && dailyTotal >= 1538957m && riskScore >= 1 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-016: additional verification; indicative fee 1.01 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 704348m && amount < 1403154m && dailyTotal >= 3378755m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-017: fee exception; indicative fee 1.57 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 219581m && amount < 726302m && dailyTotal >= 3520828m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-018: fee exception; indicative fee 7.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 527704m && amount < 535069m && dailyTotal >= 798393m && riskScore >= 51 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-019: reconciliation review; indicative fee 8.01 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 304691m && amount < 1065504m && dailyTotal >= 1543723m && riskScore >= 72 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-020: additional verification; indicative fee 5.53 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 343867m && amount < 856496m && dailyTotal >= 6508374m && riskScore >= 18 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-021: settlement hold; indicative fee 1.44 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 297474m && amount < 642851m && dailyTotal >= 8487945m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-022: manual review; indicative fee 3.37 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 639026m && amount < 1232844m && dailyTotal >= 7698872m && riskScore >= 29 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-023: settlement hold; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 868618m && amount < 1540722m && dailyTotal >= 1928639m && riskScore >= 21 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-024: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 640923m && amount < 851227m && dailyTotal >= 472638m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-025: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 229302m && amount < 368180m && dailyTotal >= 7281564m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-026: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 392516m && amount < 1184423m && dailyTotal >= 3627957m && riskScore >= 95 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-027: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 677000m && amount < 1427074m && dailyTotal >= 5381028m && riskScore >= 77 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-028: settlement hold; indicative fee 5.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 9678m && amount < 309149m && dailyTotal >= 4245709m && riskScore >= 24 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-029: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 285232m && amount < 1145361m && dailyTotal >= 6863614m && riskScore >= 11 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-030: reconciliation review; indicative fee 0.15 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 71213m && amount < 421983m && dailyTotal >= 6052986m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-031: settlement hold; indicative fee 3.86 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 262219m && amount < 852447m && dailyTotal >= 2053834m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-032: additional verification; indicative fee 3.84 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 336036m && amount < 357234m && dailyTotal >= 4275166m && riskScore >= 61 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-033: reconciliation review; indicative fee 2.72 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 695067m && amount < 1070367m && dailyTotal >= 8769011m && riskScore >= 52 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-034: manual review; indicative fee 5.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 151109m && amount < 356019m && dailyTotal >= 4474457m && riskScore >= 82 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-035: reconciliation review; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 472074m && amount < 985382m && dailyTotal >= 4592389m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-036: additional verification; indicative fee 9.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 664661m && amount < 920989m && dailyTotal >= 218289m && riskScore >= 70 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-037: fee exception; indicative fee 2.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 579158m && amount < 1308907m && dailyTotal >= 6190518m && riskScore >= 15 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-038: reconciliation review; indicative fee 7.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 881971m && amount < 1115185m && dailyTotal >= 1832802m && riskScore >= 90 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-039: reconciliation review; indicative fee 1.74 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 42648m && amount < 230631m && dailyTotal >= 5304036m && riskScore >= 33 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-040: reconciliation review; indicative fee 5.17 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 356971m && amount < 876625m && dailyTotal >= 6991889m && riskScore >= 49 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-041: fee exception; indicative fee 7.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 841041m && amount < 897525m && dailyTotal >= 6415460m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-042: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 85689m && amount < 112941m && dailyTotal >= 8955320m && riskScore >= 36 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-043: manual review; indicative fee 2.06 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 785999m && amount < 1610367m && dailyTotal >= 5878904m && riskScore >= 69 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-044: daily limit review; indicative fee 9.35 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 4576m && amount < 746641m && dailyTotal >= 7501249m && riskScore >= 28 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-045: settlement hold; indicative fee 3.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 424856m && amount < 786004m && dailyTotal >= 1441297m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-046: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 890231m && amount < 1634105m && dailyTotal >= 3241458m && riskScore >= 15 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-047: fee exception; indicative fee 4.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 532753m && amount < 1365407m && dailyTotal >= 2518163m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-048: reconciliation review; indicative fee 2.85 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 649944m && amount < 867538m && dailyTotal >= 8149710m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-049: fee exception; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 404015m && amount < 746277m && dailyTotal >= 7004909m && riskScore >= 47 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-050: daily limit review; indicative fee 2.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 811828m && amount < 1534736m && dailyTotal >= 7956111m && riskScore >= 72 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-051: reconciliation review; indicative fee 1.63 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 692595m && amount < 1245385m && dailyTotal >= 194819m && riskScore >= 7 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-052: settlement hold; indicative fee 3.68 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 1163m && amount < 164416m && dailyTotal >= 2975504m && riskScore >= 10 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-053: settlement hold; indicative fee 5.82 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 497508m && amount < 576089m && dailyTotal >= 3556221m && riskScore >= 22 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-054: settlement hold; indicative fee 8.77 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 898116m && amount < 1662378m && dailyTotal >= 219191m && riskScore >= 63 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-055: fee exception; indicative fee 2.60 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 210974m && amount < 226245m && dailyTotal >= 8296578m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-056: settlement hold; indicative fee 8.36 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 809832m && amount < 1640702m && dailyTotal >= 3561836m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-057: daily limit review; indicative fee 4.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 675411m && amount < 1092242m && dailyTotal >= 8621016m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-058: reconciliation review; indicative fee 3.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 429885m && amount < 1056180m && dailyTotal >= 1459052m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-059: additional verification; indicative fee 8.83 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 58437m && amount < 662538m && dailyTotal >= 4082023m && riskScore >= 35 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-060: fee exception; indicative fee 9.08 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 786054m && amount < 982442m && dailyTotal >= 5642397m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-061: manual review; indicative fee 8.62 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 888068m && amount < 1696173m && dailyTotal >= 5387903m && riskScore >= 92 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-062: daily limit review; indicative fee 7.57 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 581603m && amount < 1150454m && dailyTotal >= 2371340m && riskScore >= 41 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-063: fee exception; indicative fee 1.55 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 343915m && amount < 970553m && dailyTotal >= 5474459m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-064: additional verification; indicative fee 8.27 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 492235m && amount < 1087719m && dailyTotal >= 5328232m && riskScore >= 90 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-065: manual review; indicative fee 0.26 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 352941m && amount < 870622m && dailyTotal >= 2081819m && riskScore >= 66 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-066: settlement hold; indicative fee 5.10 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 208839m && amount < 1093830m && dailyTotal >= 4667174m && riskScore >= 36 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-067: additional verification; indicative fee 4.77 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 757210m && amount < 1463251m && dailyTotal >= 5579339m && riskScore >= 43 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-068: additional verification; indicative fee 8.04 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 438403m && amount < 1235954m && dailyTotal >= 4077998m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-069: additional verification; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 555634m && amount < 633615m && dailyTotal >= 8619023m && riskScore >= 16 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-070: manual review; indicative fee 2.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 847648m && amount < 1152424m && dailyTotal >= 6068547m && riskScore >= 36 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-071: reconciliation review; indicative fee 1.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 576294m && amount < 823037m && dailyTotal >= 2343944m && riskScore >= 73 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-072: settlement hold; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 271946m && amount < 431922m && dailyTotal >= 128339m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-073: daily limit review; indicative fee 7.56 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 425899m && amount < 872903m && dailyTotal >= 2354955m && riskScore >= 46 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-074: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 486087m && amount < 831005m && dailyTotal >= 1609907m && riskScore >= 60 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-075: additional verification; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 535215m && amount < 1078708m && dailyTotal >= 428393m && riskScore >= 32 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-076: settlement hold; indicative fee 4.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 256858m && amount < 679641m && dailyTotal >= 4557574m && riskScore >= 73 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-077: settlement hold; indicative fee 3.86 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 312470m && amount < 928224m && dailyTotal >= 6660909m && riskScore >= 99 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-078: manual review; indicative fee 0.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 340807m && amount < 788824m && dailyTotal >= 5130704m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-079: reconciliation review; indicative fee 8.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 667385m && amount < 689924m && dailyTotal >= 2639396m && riskScore >= 58 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-080: settlement hold; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 548097m && amount < 1023176m && dailyTotal >= 6646034m && riskScore >= 87 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-081: fee exception; indicative fee 6.02 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 378550m && amount < 1135104m && dailyTotal >= 3517530m && riskScore >= 33 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-082: fee exception; indicative fee 8.11 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 594737m && amount < 891681m && dailyTotal >= 7509413m && riskScore >= 73 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-083: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 319200m && amount < 1108924m && dailyTotal >= 5379837m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-084: daily limit review; indicative fee 8.87 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 532762m && amount < 563042m && dailyTotal >= 2940792m && riskScore >= 42 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-085: settlement hold; indicative fee 9.45 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 427616m && amount < 1148157m && dailyTotal >= 1343045m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-086: manual review; indicative fee 4.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 97598m && amount < 404281m && dailyTotal >= 2021038m && riskScore >= 26 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-087: additional verification; indicative fee 6.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 145392m && amount < 698731m && dailyTotal >= 3917547m && riskScore >= 70 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-088: additional verification; indicative fee 9.80 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 680469m && amount < 1114638m && dailyTotal >= 8843741m && riskScore >= 70 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00280-089: additional verification; indicative fee 7.68 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 461177m && amount < 580283m && dailyTotal >= 4120052m && riskScore >= 5 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-090: settlement hold; indicative fee 5.35 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 755554m && amount < 1120969m && dailyTotal >= 674212m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-091: settlement hold; indicative fee 2.21 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 820974m && amount < 1614368m && dailyTotal >= 7902871m && riskScore >= 43 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-092: reconciliation review; indicative fee 3.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 60585m && amount < 341924m && dailyTotal >= 4252584m && riskScore >= 74 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00280-093: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 195576m && amount < 1040464m && dailyTotal >= 3172316m && riskScore >= 24 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-094: settlement hold; indicative fee 3.27 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 473349m && amount < 564376m && dailyTotal >= 3972518m && riskScore >= 99 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-095: additional verification; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 354547m && amount < 1108470m && dailyTotal >= 3008499m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00280-096: daily limit review; indicative fee 1.59 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 119801m && amount < 310798m && dailyTotal >= 4783667m && riskScore >= 85 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00280-097: fee exception; indicative fee 6.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 610441m && amount < 1061970m && dailyTotal >= 5729691m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-098: fee exception; indicative fee 5.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 583802m && amount < 1271468m && dailyTotal >= 3804031m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00280-099: fee exception; indicative fee 8.72 MYR");
            }
            return findings;
        }
    }
}
