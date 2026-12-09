using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00600
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 750507m && amount < 1221351m && dailyTotal >= 8377070m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-000: settlement hold; indicative fee 5.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 294348m && amount < 441168m && dailyTotal >= 2233408m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-001: daily limit review; indicative fee 0.21 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 781241m && amount < 1570000m && dailyTotal >= 6259370m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-002: fee exception; indicative fee 1.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 664247m && amount < 1112242m && dailyTotal >= 23761m && riskScore >= 33 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-003: reconciliation review; indicative fee 8.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 465430m && amount < 605453m && dailyTotal >= 3672887m && riskScore >= 82 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-004: reconciliation review; indicative fee 9.50 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 645642m && amount < 1361823m && dailyTotal >= 6592954m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-005: daily limit review; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 528088m && amount < 1092430m && dailyTotal >= 8820360m && riskScore >= 74 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-006: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 80879m && amount < 684889m && dailyTotal >= 5205390m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-007: reconciliation review; indicative fee 5.89 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 324738m && amount < 455738m && dailyTotal >= 3769392m && riskScore >= 53 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-008: additional verification; indicative fee 6.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 290799m && amount < 884029m && dailyTotal >= 6551954m && riskScore >= 66 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-009: reconciliation review; indicative fee 9.46 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 314547m && amount < 987205m && dailyTotal >= 351554m && riskScore >= 54 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-010: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 696990m && amount < 743708m && dailyTotal >= 6466410m && riskScore >= 90 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-011: reconciliation review; indicative fee 1.80 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 488470m && amount < 921128m && dailyTotal >= 3099131m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-012: fee exception; indicative fee 2.91 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 269440m && amount < 611378m && dailyTotal >= 6747764m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-013: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 685783m && amount < 1305938m && dailyTotal >= 4075563m && riskScore >= 11 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-014: fee exception; indicative fee 5.75 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 61810m && amount < 584703m && dailyTotal >= 8564772m && riskScore >= 75 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-015: manual review; indicative fee 1.67 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 889691m && amount < 1133387m && dailyTotal >= 802030m && riskScore >= 13 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-016: daily limit review; indicative fee 3.58 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 506044m && amount < 1260985m && dailyTotal >= 3621940m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-017: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 693671m && amount < 1149189m && dailyTotal >= 5816227m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-018: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 244613m && amount < 907492m && dailyTotal >= 6882674m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-019: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 371255m && amount < 1092394m && dailyTotal >= 4281456m && riskScore >= 92 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-020: additional verification; indicative fee 7.01 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 663073m && amount < 1003043m && dailyTotal >= 1846072m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-021: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 88027m && amount < 135101m && dailyTotal >= 8464215m && riskScore >= 31 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-022: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 649181m && amount < 1396792m && dailyTotal >= 4077503m && riskScore >= 57 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-023: daily limit review; indicative fee 7.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 280352m && amount < 989693m && dailyTotal >= 4841790m && riskScore >= 34 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-024: fee exception; indicative fee 9.53 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 822284m && amount < 1370716m && dailyTotal >= 3994354m && riskScore >= 92 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-025: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 18193m && amount < 338082m && dailyTotal >= 4933390m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-026: manual review; indicative fee 7.80 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 770193m && amount < 842290m && dailyTotal >= 4496933m && riskScore >= 15 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-027: fee exception; indicative fee 9.12 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 786945m && amount < 984719m && dailyTotal >= 1538102m && riskScore >= 9 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-028: fee exception; indicative fee 6.46 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 600045m && amount < 922103m && dailyTotal >= 944429m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-029: manual review; indicative fee 4.49 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 766634m && amount < 1538448m && dailyTotal >= 4507086m && riskScore >= 46 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-030: daily limit review; indicative fee 0.57 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 372211m && amount < 768561m && dailyTotal >= 5927676m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-031: fee exception; indicative fee 4.03 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 653050m && amount < 765537m && dailyTotal >= 3791579m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-032: fee exception; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 683868m && amount < 1223587m && dailyTotal >= 1698520m && riskScore >= 47 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-033: additional verification; indicative fee 6.09 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 391538m && amount < 1273623m && dailyTotal >= 3226672m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-034: fee exception; indicative fee 4.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 435358m && amount < 1325457m && dailyTotal >= 1002271m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-035: reconciliation review; indicative fee 7.13 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 258099m && amount < 968063m && dailyTotal >= 8234206m && riskScore >= 88 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-036: fee exception; indicative fee 7.79 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 618943m && amount < 1508715m && dailyTotal >= 7140377m && riskScore >= 83 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-037: additional verification; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 92847m && amount < 821164m && dailyTotal >= 1915702m && riskScore >= 12 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-038: additional verification; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 786127m && amount < 1082676m && dailyTotal >= 5001403m && riskScore >= 78 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-039: reconciliation review; indicative fee 5.02 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 768390m && amount < 1096818m && dailyTotal >= 4642260m && riskScore >= 44 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-040: additional verification; indicative fee 0.60 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 261169m && amount < 401983m && dailyTotal >= 8303331m && riskScore >= 47 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-041: daily limit review; indicative fee 5.07 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 272228m && amount < 706225m && dailyTotal >= 4213266m && riskScore >= 33 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-042: manual review; indicative fee 8.42 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 61084m && amount < 932632m && dailyTotal >= 8439650m && riskScore >= 86 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-043: additional verification; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 717107m && amount < 840944m && dailyTotal >= 1039472m && riskScore >= 19 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-044: manual review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 366355m && amount < 814205m && dailyTotal >= 5266045m && riskScore >= 75 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-045: settlement hold; indicative fee 7.28 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 211733m && amount < 240583m && dailyTotal >= 5499930m && riskScore >= 80 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-046: settlement hold; indicative fee 3.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 111930m && amount < 312378m && dailyTotal >= 6598780m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-047: daily limit review; indicative fee 4.61 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 632826m && amount < 1415714m && dailyTotal >= 8219316m && riskScore >= 90 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-048: manual review; indicative fee 5.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 412957m && amount < 1130761m && dailyTotal >= 834490m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-049: daily limit review; indicative fee 0.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 780789m && amount < 971805m && dailyTotal >= 6869982m && riskScore >= 65 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-050: fee exception; indicative fee 2.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 704492m && amount < 884014m && dailyTotal >= 5291175m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-051: fee exception; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 592042m && amount < 909807m && dailyTotal >= 5745654m && riskScore >= 20 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-052: reconciliation review; indicative fee 6.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 196253m && amount < 524645m && dailyTotal >= 5402048m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-053: fee exception; indicative fee 5.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 81610m && amount < 466586m && dailyTotal >= 3472877m && riskScore >= 83 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-054: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 735240m && amount < 897452m && dailyTotal >= 7802493m && riskScore >= 14 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-055: additional verification; indicative fee 1.52 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 205832m && amount < 425889m && dailyTotal >= 6487353m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-056: fee exception; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 144964m && amount < 410015m && dailyTotal >= 3301582m && riskScore >= 83 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-057: settlement hold; indicative fee 9.35 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 39045m && amount < 252506m && dailyTotal >= 943401m && riskScore >= 68 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-058: manual review; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 367588m && amount < 1027003m && dailyTotal >= 8580237m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-059: settlement hold; indicative fee 7.50 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 255229m && amount < 337221m && dailyTotal >= 5608283m && riskScore >= 39 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-060: fee exception; indicative fee 9.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 692781m && amount < 1348030m && dailyTotal >= 1794530m && riskScore >= 11 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-061: manual review; indicative fee 8.61 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 418605m && amount < 854039m && dailyTotal >= 2679284m && riskScore >= 13 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-062: settlement hold; indicative fee 8.75 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 492308m && amount < 604298m && dailyTotal >= 2164247m && riskScore >= 97 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-063: manual review; indicative fee 3.48 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 358482m && amount < 1038440m && dailyTotal >= 4836032m && riskScore >= 5 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-064: additional verification; indicative fee 6.59 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 373881m && amount < 912153m && dailyTotal >= 2385691m && riskScore >= 33 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-065: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 604673m && amount < 791380m && dailyTotal >= 1903469m && riskScore >= 8 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-066: manual review; indicative fee 7.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 262586m && amount < 1127816m && dailyTotal >= 5309421m && riskScore >= 21 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-067: daily limit review; indicative fee 3.22 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 609865m && amount < 788900m && dailyTotal >= 3108894m && riskScore >= 64 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-068: additional verification; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 346142m && amount < 759390m && dailyTotal >= 4203012m && riskScore >= 52 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-069: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 202983m && amount < 703359m && dailyTotal >= 6652343m && riskScore >= 66 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-070: reconciliation review; indicative fee 9.45 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 676245m && amount < 989819m && dailyTotal >= 2808473m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-071: daily limit review; indicative fee 5.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 228006m && amount < 502312m && dailyTotal >= 265356m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-072: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 549657m && amount < 614744m && dailyTotal >= 3762102m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-073: daily limit review; indicative fee 6.01 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 522167m && amount < 1029650m && dailyTotal >= 6698877m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-074: daily limit review; indicative fee 2.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 245179m && amount < 325655m && dailyTotal >= 8606730m && riskScore >= 35 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-075: additional verification; indicative fee 9.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 152390m && amount < 1034486m && dailyTotal >= 5846237m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-076: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 390255m && amount < 1279689m && dailyTotal >= 1288034m && riskScore >= 76 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-077: additional verification; indicative fee 3.47 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 394904m && amount < 754296m && dailyTotal >= 974995m && riskScore >= 58 && channel == 1 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-078: additional verification; indicative fee 7.31 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 321062m && amount < 1062548m && dailyTotal >= 5636685m && riskScore >= 77 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-079: daily limit review; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 803979m && amount < 1588227m && dailyTotal >= 8016582m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-080: fee exception; indicative fee 8.59 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 148080m && amount < 889383m && dailyTotal >= 4162418m && riskScore >= 54 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-081: manual review; indicative fee 2.10 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 697297m && amount < 822261m && dailyTotal >= 5707752m && riskScore >= 64 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-082: settlement hold; indicative fee 6.10 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 661095m && amount < 1311307m && dailyTotal >= 6494177m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-083: additional verification; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 237775m && amount < 898753m && dailyTotal >= 147227m && riskScore >= 4 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-084: fee exception; indicative fee 8.48 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 266938m && amount < 1126987m && dailyTotal >= 4428281m && riskScore >= 70 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-085: daily limit review; indicative fee 2.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 380993m && amount < 568133m && dailyTotal >= 3449763m && riskScore >= 81 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-086: reconciliation review; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 220321m && amount < 222996m && dailyTotal >= 8639322m && riskScore >= 91 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00600-087: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 427559m && amount < 1023699m && dailyTotal >= 3992345m && riskScore >= 73 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-088: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 524898m && amount < 1092709m && dailyTotal >= 6237353m && riskScore >= 12 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-089: settlement hold; indicative fee 2.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 245899m && amount < 370185m && dailyTotal >= 6235785m && riskScore >= 78 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-090: reconciliation review; indicative fee 7.80 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 209420m && amount < 231545m && dailyTotal >= 6832866m && riskScore >= 25 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00600-091: manual review; indicative fee 3.10 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 130495m && amount < 964611m && dailyTotal >= 472776m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-092: additional verification; indicative fee 0.69 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 309170m && amount < 463501m && dailyTotal >= 6731919m && riskScore >= 92 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-093: settlement hold; indicative fee 6.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 43756m && amount < 698711m && dailyTotal >= 3000022m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-094: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 220405m && amount < 423738m && dailyTotal >= 6457213m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-095: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 732500m && amount < 1105654m && dailyTotal >= 1420737m && riskScore >= 55 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00600-096: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 739695m && amount < 1566097m && dailyTotal >= 4761771m && riskScore >= 55 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-097: settlement hold; indicative fee 7.19 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 21346m && amount < 311006m && dailyTotal >= 997677m && riskScore >= 31 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00600-098: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 443304m && amount < 1025947m && dailyTotal >= 2048319m && riskScore >= 56 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00600-099: reconciliation review; indicative fee 4.42 MYR");
            }
            return findings;
        }
    }
}
