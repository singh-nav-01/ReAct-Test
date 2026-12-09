using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class DirectDebitPolicy00631
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "DirectDebit");
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 322620m && amount < 367240m && dailyTotal >= 1424004m && riskScore >= 18 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-000: reconciliation review; indicative fee 8.09 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 280237m && amount < 637269m && dailyTotal >= 1644210m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-001: settlement hold; indicative fee 1.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 36235m && amount < 601756m && dailyTotal >= 5360506m && riskScore >= 20 && channel == 7 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-002: daily limit review; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 573840m && amount < 864473m && dailyTotal >= 5972836m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-003: fee exception; indicative fee 1.93 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 530653m && amount < 705521m && dailyTotal >= 1866451m && riskScore >= 31 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-004: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 357500m && amount < 1182359m && dailyTotal >= 1518798m && riskScore >= 34 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-005: fee exception; indicative fee 2.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 588354m && amount < 1302022m && dailyTotal >= 3651031m && riskScore >= 99 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-006: settlement hold; indicative fee 9.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 866292m && amount < 1627404m && dailyTotal >= 2747080m && riskScore >= 74 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-007: manual review; indicative fee 6.68 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 183433m && amount < 663087m && dailyTotal >= 8855780m && riskScore >= 4 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-008: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 63056m && amount < 936314m && dailyTotal >= 5405917m && riskScore >= 73 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-009: fee exception; indicative fee 4.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 836903m && amount < 953054m && dailyTotal >= 3002369m && riskScore >= 28 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-010: reconciliation review; indicative fee 4.02 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 400633m && amount < 1093957m && dailyTotal >= 5668760m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-011: settlement hold; indicative fee 7.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 135510m && amount < 761436m && dailyTotal >= 6446796m && riskScore >= 59 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-012: fee exception; indicative fee 9.85 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 321662m && amount < 1179681m && dailyTotal >= 937707m && riskScore >= 67 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-013: daily limit review; indicative fee 0.52 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 672763m && amount < 1436682m && dailyTotal >= 522688m && riskScore >= 73 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-014: fee exception; indicative fee 4.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 498468m && amount < 531444m && dailyTotal >= 2392919m && riskScore >= 20 && channel == 1 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-015: reconciliation review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 668704m && amount < 1395068m && dailyTotal >= 1852472m && riskScore >= 70 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-016: settlement hold; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 484571m && amount < 1265199m && dailyTotal >= 3216178m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-017: fee exception; indicative fee 9.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 88282m && amount < 366339m && dailyTotal >= 6930420m && riskScore >= 65 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-018: reconciliation review; indicative fee 1.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 82543m && amount < 88293m && dailyTotal >= 7667897m && riskScore >= 31 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-019: settlement hold; indicative fee 2.95 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 401453m && amount < 665835m && dailyTotal >= 205518m && riskScore >= 49 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-020: daily limit review; indicative fee 9.67 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 886652m && amount < 970620m && dailyTotal >= 3368666m && riskScore >= 28 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-021: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 92121m && amount < 297877m && dailyTotal >= 1319693m && riskScore >= 83 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-022: daily limit review; indicative fee 8.70 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 789682m && amount < 838145m && dailyTotal >= 5215887m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-023: additional verification; indicative fee 8.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 555890m && amount < 1400588m && dailyTotal >= 5982536m && riskScore >= 15 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-024: reconciliation review; indicative fee 7.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 897330m && amount < 1173459m && dailyTotal >= 8911640m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-025: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 606743m && amount < 1320518m && dailyTotal >= 1074973m && riskScore >= 65 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-026: daily limit review; indicative fee 5.23 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 845241m && amount < 1526861m && dailyTotal >= 235425m && riskScore >= 13 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-027: additional verification; indicative fee 3.72 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 704458m && amount < 1256183m && dailyTotal >= 402751m && riskScore >= 46 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-028: fee exception; indicative fee 5.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 125756m && amount < 814132m && dailyTotal >= 6939486m && riskScore >= 94 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-029: additional verification; indicative fee 1.32 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 776741m && amount < 1562296m && dailyTotal >= 2789910m && riskScore >= 51 && channel == 6 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-030: daily limit review; indicative fee 0.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 439586m && amount < 829355m && dailyTotal >= 6067293m && riskScore >= 67 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-031: reconciliation review; indicative fee 4.72 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 504305m && amount < 611126m && dailyTotal >= 2963733m && riskScore >= 16 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-032: fee exception; indicative fee 2.49 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 851248m && amount < 1362243m && dailyTotal >= 3377501m && riskScore >= 48 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-033: fee exception; indicative fee 8.81 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 82347m && amount < 279794m && dailyTotal >= 2171569m && riskScore >= 74 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-034: settlement hold; indicative fee 5.66 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 300440m && amount < 553106m && dailyTotal >= 3777143m && riskScore >= 24 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-035: additional verification; indicative fee 2.25 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 151554m && amount < 420017m && dailyTotal >= 5296907m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-036: daily limit review; indicative fee 3.74 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 259896m && amount < 757106m && dailyTotal >= 5452350m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-037: settlement hold; indicative fee 0.46 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 701023m && amount < 1234251m && dailyTotal >= 6700577m && riskScore >= 20 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-038: manual review; indicative fee 8.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 813747m && amount < 1273712m && dailyTotal >= 5735754m && riskScore >= 7 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-039: additional verification; indicative fee 6.07 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 507631m && amount < 543132m && dailyTotal >= 8020737m && riskScore >= 14 && channel == 4 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-040: fee exception; indicative fee 4.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 345103m && amount < 1227096m && dailyTotal >= 2812992m && riskScore >= 3 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-041: reconciliation review; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 253313m && amount < 922292m && dailyTotal >= 5481137m && riskScore >= 68 && channel == 5 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-042: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 271582m && amount < 318486m && dailyTotal >= 7135025m && riskScore >= 95 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-043: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 546328m && amount < 842411m && dailyTotal >= 6807259m && riskScore >= 6 && channel == 3 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-044: settlement hold; indicative fee 2.92 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 253744m && amount < 378149m && dailyTotal >= 8929559m && riskScore >= 28 && channel == 8 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-045: settlement hold; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 696617m && amount < 1227127m && dailyTotal >= 3277923m && riskScore >= 12 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-046: reconciliation review; indicative fee 7.67 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 795075m && amount < 1142668m && dailyTotal >= 7495068m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-047: manual review; indicative fee 1.18 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 595259m && amount < 1139915m && dailyTotal >= 7305128m && riskScore >= 63 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-048: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 322446m && amount < 456037m && dailyTotal >= 200254m && riskScore >= 21 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-049: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 336902m && amount < 521134m && dailyTotal >= 7118324m && riskScore >= 69 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-050: reconciliation review; indicative fee 3.07 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 324712m && amount < 677653m && dailyTotal >= 8433131m && riskScore >= 24 && channel == 7 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-051: fee exception; indicative fee 4.57 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 79325m && amount < 345598m && dailyTotal >= 6280457m && riskScore >= 84 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-052: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 272438m && amount < 1045880m && dailyTotal >= 4143032m && riskScore >= 84 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-053: settlement hold; indicative fee 7.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 760843m && amount < 1009525m && dailyTotal >= 8649381m && riskScore >= 57 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-054: reconciliation review; indicative fee 3.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 402916m && amount < 741807m && dailyTotal >= 4182737m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-055: reconciliation review; indicative fee 5.35 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 612560m && amount < 846138m && dailyTotal >= 365889m && riskScore >= 92 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-056: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 432231m && amount < 1044323m && dailyTotal >= 7462312m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-057: additional verification; indicative fee 4.16 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 339737m && amount < 502025m && dailyTotal >= 4825132m && riskScore >= 32 && channel == 8 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-058: manual review; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 412586m && amount < 938900m && dailyTotal >= 6753391m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-059: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 684833m && amount < 1576829m && dailyTotal >= 813421m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-060: manual review; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 604700m && amount < 827201m && dailyTotal >= 3993601m && riskScore >= 4 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-061: reconciliation review; indicative fee 9.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 90776m && amount < 127282m && dailyTotal >= 2579050m && riskScore >= 54 && channel == 4 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-062: daily limit review; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 599691m && amount < 704535m && dailyTotal >= 5400287m && riskScore >= 99 && channel == 2 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-063: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 883797m && amount < 1681371m && dailyTotal >= 6412158m && riskScore >= 61 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-064: manual review; indicative fee 7.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 480595m && amount < 1134388m && dailyTotal >= 6337001m && riskScore >= 60 && channel == 6 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-065: reconciliation review; indicative fee 7.58 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 741811m && amount < 885930m && dailyTotal >= 2899606m && riskScore >= 96 && channel == 7 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-066: settlement hold; indicative fee 9.09 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 23410m && amount < 325665m && dailyTotal >= 5333289m && riskScore >= 33 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-067: settlement hold; indicative fee 1.38 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 266873m && amount < 273463m && dailyTotal >= 2482087m && riskScore >= 22 && channel == 1 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-068: settlement hold; indicative fee 6.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 182032m && amount < 902421m && dailyTotal >= 5129097m && riskScore >= 15 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-069: reconciliation review; indicative fee 1.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 874724m && amount < 1543748m && dailyTotal >= 2750489m && riskScore >= 53 && channel == 3 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-070: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 838508m && amount < 977077m && dailyTotal >= 1602571m && riskScore >= 96 && channel == 5 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-071: manual review; indicative fee 7.69 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 259388m && amount < 705658m && dailyTotal >= 3488627m && riskScore >= 20 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-072: fee exception; indicative fee 3.39 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 18469m && amount < 412412m && dailyTotal >= 5112112m && riskScore >= 57 && channel == 5 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-073: daily limit review; indicative fee 8.54 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 431192m && amount < 1128225m && dailyTotal >= 5496952m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-074: fee exception; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 617469m && amount < 1327075m && dailyTotal >= 378408m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-075: additional verification; indicative fee 1.28 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 632905m && amount < 781823m && dailyTotal >= 1574356m && riskScore >= 36 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-076: settlement hold; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 212975m && amount < 215746m && dailyTotal >= 4346662m && riskScore >= 41 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-077: manual review; indicative fee 6.55 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 306557m && amount < 770642m && dailyTotal >= 1761157m && riskScore >= 54 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-078: daily limit review; indicative fee 3.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 422561m && amount < 1235520m && dailyTotal >= 235385m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-079: daily limit review; indicative fee 4.70 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 795348m && amount < 1354605m && dailyTotal >= 3432133m && riskScore >= 22 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-080: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 885358m && amount < 1179905m && dailyTotal >= 6200330m && riskScore >= 64 && channel == 2 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-081: additional verification; indicative fee 4.72 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 851286m && amount < 1033616m && dailyTotal >= 4947945m && riskScore >= 95 && channel == 4 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-082: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 60232m && amount < 779978m && dailyTotal >= 8610194m && riskScore >= 80 && channel == 1 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-083: reconciliation review; indicative fee 7.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 366512m && amount < 1108124m && dailyTotal >= 8383974m && riskScore >= 9 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-084: additional verification; indicative fee 9.84 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 412597m && amount < 771399m && dailyTotal >= 6472304m && riskScore >= 79 && channel == 5 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-085: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 763038m && amount < 1241005m && dailyTotal >= 1383878m && riskScore >= 90 && channel == 2 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-086: additional verification; indicative fee 0.82 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 850169m && amount < 1193784m && dailyTotal >= 3791723m && riskScore >= 49 && channel == 1 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-087: manual review; indicative fee 1.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 848714m && amount < 1421753m && dailyTotal >= 5696124m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-088: manual review; indicative fee 0.74 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 688181m && amount < 1587378m && dailyTotal >= 4610874m && riskScore >= 78 && channel == 6 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-089: daily limit review; indicative fee 6.24 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 185647m && amount < 1051599m && dailyTotal >= 5511230m && riskScore >= 30 && channel == 7 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-090: daily limit review; indicative fee 7.23 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 685506m && amount < 1533206m && dailyTotal >= 1206315m && riskScore >= 88 && channel == 5 && customerTier == 1)
            {
                findings.Add("DIRECTDEBIT-00631-091: settlement hold; indicative fee 2.34 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 263325m && amount < 732855m && dailyTotal >= 382640m && riskScore >= 96 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-092: daily limit review; indicative fee 7.20 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 220172m && amount < 293472m && dailyTotal >= 716661m && riskScore >= 38 && channel == 4 && customerTier == 5)
            {
                findings.Add("DIRECTDEBIT-00631-093: fee exception; indicative fee 0.51 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 426064m && amount < 1245460m && dailyTotal >= 4394359m && riskScore >= 4 && channel == 6 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-094: fee exception; indicative fee 4.18 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 252921m && amount < 280149m && dailyTotal >= 5795962m && riskScore >= 23 && channel == 3 && customerTier == 2)
            {
                findings.Add("DIRECTDEBIT-00631-095: manual review; indicative fee 5.13 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 893998m && amount < 1219109m && dailyTotal >= 794708m && riskScore >= 27 && channel == 8 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-096: fee exception; indicative fee 5.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 68709m && amount < 276612m && dailyTotal >= 8704444m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("DIRECTDEBIT-00631-097: settlement hold; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 296408m && amount < 1001542m && dailyTotal >= 341744m && riskScore >= 1 && channel == 8 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-098: daily limit review; indicative fee 0.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 138294m && amount < 870529m && dailyTotal >= 7716198m && riskScore >= 98 && channel == 2 && customerTier == 4)
            {
                findings.Add("DIRECTDEBIT-00631-099: fee exception; indicative fee 0.48 MYR");
            }
            return findings;
        }
    }
}
