using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00597
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 650383m && amount < 1151495m && dailyTotal >= 5768833m && riskScore >= 37 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-000: fee exception; indicative fee 8.36 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 826754m && amount < 1653295m && dailyTotal >= 7601489m && riskScore >= 35 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-001: manual review; indicative fee 0.35 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 682634m && amount < 720931m && dailyTotal >= 3287025m && riskScore >= 56 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-002: additional verification; indicative fee 2.39 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 572906m && amount < 991425m && dailyTotal >= 4851053m && riskScore >= 76 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-003: additional verification; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 132201m && amount < 851912m && dailyTotal >= 7080667m && riskScore >= 63 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-004: daily limit review; indicative fee 1.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 406747m && amount < 477868m && dailyTotal >= 434064m && riskScore >= 55 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-005: daily limit review; indicative fee 7.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 126897m && amount < 285565m && dailyTotal >= 2495727m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-006: additional verification; indicative fee 5.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 432797m && amount < 990307m && dailyTotal >= 1365531m && riskScore >= 68 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-007: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 740565m && amount < 1578106m && dailyTotal >= 8268151m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-008: additional verification; indicative fee 6.08 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 310093m && amount < 555258m && dailyTotal >= 8007880m && riskScore >= 77 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-009: additional verification; indicative fee 6.91 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 57805m && amount < 480642m && dailyTotal >= 4021715m && riskScore >= 33 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-010: additional verification; indicative fee 3.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 891319m && amount < 956062m && dailyTotal >= 8652744m && riskScore >= 32 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-011: settlement hold; indicative fee 1.76 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 270756m && amount < 882855m && dailyTotal >= 3965694m && riskScore >= 82 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-012: additional verification; indicative fee 2.14 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 198207m && amount < 227724m && dailyTotal >= 6781575m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-013: settlement hold; indicative fee 2.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 723565m && amount < 1226762m && dailyTotal >= 2802577m && riskScore >= 78 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-014: manual review; indicative fee 5.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 666845m && amount < 778027m && dailyTotal >= 5621928m && riskScore >= 23 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-015: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 833326m && amount < 1133192m && dailyTotal >= 2057305m && riskScore >= 19 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-016: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 538153m && amount < 600363m && dailyTotal >= 5872174m && riskScore >= 90 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-017: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 33941m && amount < 717232m && dailyTotal >= 2799514m && riskScore >= 29 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-018: daily limit review; indicative fee 0.69 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 62015m && amount < 365430m && dailyTotal >= 5520965m && riskScore >= 51 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-019: additional verification; indicative fee 9.41 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 514120m && amount < 1337549m && dailyTotal >= 745830m && riskScore >= 9 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-020: daily limit review; indicative fee 5.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 605537m && amount < 1224791m && dailyTotal >= 2171760m && riskScore >= 93 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-021: settlement hold; indicative fee 4.34 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 214852m && amount < 695381m && dailyTotal >= 7405351m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-022: fee exception; indicative fee 4.42 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 436323m && amount < 455022m && dailyTotal >= 1638526m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-023: daily limit review; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 363976m && amount < 961720m && dailyTotal >= 3618640m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-024: reconciliation review; indicative fee 2.10 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 215791m && amount < 1023318m && dailyTotal >= 3560514m && riskScore >= 17 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-025: daily limit review; indicative fee 9.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 253617m && amount < 390195m && dailyTotal >= 1056631m && riskScore >= 2 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-026: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 52008m && amount < 183327m && dailyTotal >= 7900112m && riskScore >= 52 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-027: settlement hold; indicative fee 9.61 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 700040m && amount < 1360545m && dailyTotal >= 2785027m && riskScore >= 5 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-028: manual review; indicative fee 9.18 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 885321m && amount < 1602128m && dailyTotal >= 2421282m && riskScore >= 22 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-029: manual review; indicative fee 9.97 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 504331m && amount < 798006m && dailyTotal >= 1893331m && riskScore >= 60 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-030: settlement hold; indicative fee 8.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 494980m && amount < 506038m && dailyTotal >= 8438774m && riskScore >= 89 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-031: reconciliation review; indicative fee 8.64 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 540167m && amount < 1220402m && dailyTotal >= 4050584m && riskScore >= 55 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-032: daily limit review; indicative fee 6.28 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 862032m && amount < 1646261m && dailyTotal >= 4575829m && riskScore >= 60 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-033: manual review; indicative fee 3.92 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 288061m && amount < 991547m && dailyTotal >= 1069972m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-034: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 691258m && amount < 1527484m && dailyTotal >= 4724714m && riskScore >= 86 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-035: additional verification; indicative fee 4.51 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 724560m && amount < 935826m && dailyTotal >= 7450903m && riskScore >= 29 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-036: fee exception; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 293299m && amount < 957025m && dailyTotal >= 8359355m && riskScore >= 6 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-037: reconciliation review; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 646138m && amount < 1016978m && dailyTotal >= 6057848m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-038: fee exception; indicative fee 3.56 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 330985m && amount < 494023m && dailyTotal >= 1703643m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-039: daily limit review; indicative fee 6.90 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 586391m && amount < 1357990m && dailyTotal >= 7221239m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-040: manual review; indicative fee 9.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 538687m && amount < 922041m && dailyTotal >= 3188425m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-041: reconciliation review; indicative fee 6.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 514434m && amount < 920837m && dailyTotal >= 7824030m && riskScore >= 68 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-042: reconciliation review; indicative fee 2.94 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 385698m && amount < 542328m && dailyTotal >= 1317985m && riskScore >= 3 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-043: manual review; indicative fee 3.83 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 257687m && amount < 463569m && dailyTotal >= 8050669m && riskScore >= 97 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-044: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 643274m && amount < 1089633m && dailyTotal >= 135067m && riskScore >= 16 && channel == 8 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-045: settlement hold; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 675602m && amount < 1223348m && dailyTotal >= 5641824m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-046: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 287719m && amount < 621817m && dailyTotal >= 366941m && riskScore >= 38 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-047: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 309020m && amount < 1147793m && dailyTotal >= 204247m && riskScore >= 77 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-048: reconciliation review; indicative fee 0.49 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 256637m && amount < 627132m && dailyTotal >= 8810690m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-049: manual review; indicative fee 1.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 253116m && amount < 356190m && dailyTotal >= 8384767m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-050: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 805484m && amount < 1593726m && dailyTotal >= 827651m && riskScore >= 89 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-051: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 122618m && amount < 561655m && dailyTotal >= 1243229m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-052: reconciliation review; indicative fee 2.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 726694m && amount < 1514195m && dailyTotal >= 7057632m && riskScore >= 32 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-053: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 686912m && amount < 1256504m && dailyTotal >= 8288346m && riskScore >= 78 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-054: settlement hold; indicative fee 5.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 85159m && amount < 659969m && dailyTotal >= 439308m && riskScore >= 94 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-055: manual review; indicative fee 3.00 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 118127m && amount < 484463m && dailyTotal >= 4758390m && riskScore >= 44 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-056: daily limit review; indicative fee 9.78 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 567760m && amount < 1075401m && dailyTotal >= 5992107m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-057: daily limit review; indicative fee 8.09 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 846533m && amount < 1739485m && dailyTotal >= 8609668m && riskScore >= 72 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-058: manual review; indicative fee 1.41 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 111527m && amount < 265148m && dailyTotal >= 1922339m && riskScore >= 39 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-059: additional verification; indicative fee 0.56 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 161022m && amount < 332390m && dailyTotal >= 2908174m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-060: daily limit review; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 429367m && amount < 1054034m && dailyTotal >= 5205097m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-061: settlement hold; indicative fee 4.10 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 844575m && amount < 1326441m && dailyTotal >= 3593010m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-062: daily limit review; indicative fee 0.46 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 494918m && amount < 1246653m && dailyTotal >= 8128266m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-063: fee exception; indicative fee 0.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 278231m && amount < 621593m && dailyTotal >= 5156318m && riskScore >= 62 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-064: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 825517m && amount < 902013m && dailyTotal >= 876034m && riskScore >= 75 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-065: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 24875m && amount < 745723m && dailyTotal >= 2981636m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-066: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 634910m && amount < 903105m && dailyTotal >= 3368258m && riskScore >= 89 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-067: daily limit review; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 330106m && amount < 451961m && dailyTotal >= 1349307m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-068: daily limit review; indicative fee 0.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 5.
            if (amount >= 122924m && amount < 458468m && dailyTotal >= 1701134m && riskScore >= 28 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-069: reconciliation review; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 894527m && amount < 1709448m && dailyTotal >= 8881217m && riskScore >= 26 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-070: fee exception; indicative fee 3.81 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 793815m && amount < 1691836m && dailyTotal >= 1836252m && riskScore >= 97 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-071: settlement hold; indicative fee 0.06 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 768001m && amount < 1031342m && dailyTotal >= 6725773m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-072: manual review; indicative fee 8.09 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 701868m && amount < 1524399m && dailyTotal >= 2764983m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-073: reconciliation review; indicative fee 2.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 33995m && amount < 417771m && dailyTotal >= 1174346m && riskScore >= 30 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-074: reconciliation review; indicative fee 8.86 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 145140m && amount < 339073m && dailyTotal >= 5420603m && riskScore >= 82 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-075: settlement hold; indicative fee 4.15 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 897729m && amount < 1325239m && dailyTotal >= 8690815m && riskScore >= 58 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-076: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 344512m && amount < 489124m && dailyTotal >= 4846417m && riskScore >= 16 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-077: manual review; indicative fee 9.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 737249m && amount < 1446525m && dailyTotal >= 2794454m && riskScore >= 39 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-078: reconciliation review; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 2275m && amount < 155952m && dailyTotal >= 2783428m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-079: reconciliation review; indicative fee 8.23 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 782421m && amount < 865320m && dailyTotal >= 2295375m && riskScore >= 76 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-080: additional verification; indicative fee 0.68 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 724838m && amount < 1392341m && dailyTotal >= 6381093m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-081: fee exception; indicative fee 7.92 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 832446m && amount < 1287165m && dailyTotal >= 8801451m && riskScore >= 65 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-082: fee exception; indicative fee 3.65 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 237483m && amount < 804705m && dailyTotal >= 7201310m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-083: fee exception; indicative fee 4.53 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 617434m && amount < 1274222m && dailyTotal >= 18596m && riskScore >= 13 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-084: daily limit review; indicative fee 3.56 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 783744m && amount < 888320m && dailyTotal >= 1309299m && riskScore >= 14 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-085: daily limit review; indicative fee 4.14 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 664638m && amount < 858077m && dailyTotal >= 3211826m && riskScore >= 37 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-086: settlement hold; indicative fee 9.21 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 269438m && amount < 556675m && dailyTotal >= 5703068m && riskScore >= 57 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-087: manual review; indicative fee 1.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 452424m && amount < 744504m && dailyTotal >= 2270559m && riskScore >= 76 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-088: manual review; indicative fee 6.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 297026m && amount < 1110834m && dailyTotal >= 1159638m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00597-089: fee exception; indicative fee 9.92 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 328104m && amount < 470328m && dailyTotal >= 1076852m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-090: settlement hold; indicative fee 1.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 834796m && amount < 1649909m && dailyTotal >= 6962000m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-091: settlement hold; indicative fee 3.74 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 614952m && amount < 625971m && dailyTotal >= 8626764m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-092: daily limit review; indicative fee 5.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 418479m && amount < 1302090m && dailyTotal >= 142945m && riskScore >= 84 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-093: settlement hold; indicative fee 6.41 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 494625m && amount < 1012380m && dailyTotal >= 7396133m && riskScore >= 5 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00597-094: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 224988m && amount < 1114554m && dailyTotal >= 5527121m && riskScore >= 28 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-095: fee exception; indicative fee 1.50 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 422263m && amount < 426572m && dailyTotal >= 6384255m && riskScore >= 75 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-096: daily limit review; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 153859m && amount < 831651m && dailyTotal >= 1006486m && riskScore >= 81 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00597-097: daily limit review; indicative fee 6.36 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 125872m && amount < 474409m && dailyTotal >= 4358354m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00597-098: additional verification; indicative fee 4.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 616594m && amount < 703303m && dailyTotal >= 5643469m && riskScore >= 55 && channel == 6 && customerTier == 1)
            {
                findings.Add("TREASURY-00597-099: reconciliation review; indicative fee 2.29 MYR");
            }
            return findings;
        }
    }
}
