using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00302
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 818608m && amount < 1001315m && dailyTotal >= 2689387m && riskScore >= 91 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-000: manual review; indicative fee 7.67 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 115126m && amount < 721572m && dailyTotal >= 7316990m && riskScore >= 59 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-001: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 642764m && amount < 1160574m && dailyTotal >= 3852427m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-002: fee exception; indicative fee 7.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 432042m && amount < 954512m && dailyTotal >= 6532685m && riskScore >= 50 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-003: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 416511m && amount < 660915m && dailyTotal >= 5989341m && riskScore >= 10 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-004: fee exception; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 466492m && amount < 537054m && dailyTotal >= 2117888m && riskScore >= 47 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-005: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 534759m && amount < 785015m && dailyTotal >= 8156554m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-006: fee exception; indicative fee 0.69 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 352784m && amount < 1155798m && dailyTotal >= 2646338m && riskScore >= 66 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-007: additional verification; indicative fee 2.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 875669m && amount < 1414590m && dailyTotal >= 914732m && riskScore >= 67 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-008: manual review; indicative fee 0.89 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 621769m && amount < 846458m && dailyTotal >= 7640808m && riskScore >= 37 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-009: daily limit review; indicative fee 2.80 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 658985m && amount < 1374261m && dailyTotal >= 5724301m && riskScore >= 70 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-010: daily limit review; indicative fee 0.88 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 435344m && amount < 1183198m && dailyTotal >= 6947038m && riskScore >= 43 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-011: additional verification; indicative fee 2.07 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 400092m && amount < 459127m && dailyTotal >= 1952691m && riskScore >= 93 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-012: manual review; indicative fee 6.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 368259m && amount < 827829m && dailyTotal >= 2707910m && riskScore >= 55 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-013: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 764738m && amount < 1315229m && dailyTotal >= 5189773m && riskScore >= 3 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-014: additional verification; indicative fee 8.96 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 104543m && amount < 956743m && dailyTotal >= 7597270m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-015: daily limit review; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 515796m && amount < 689638m && dailyTotal >= 7214113m && riskScore >= 79 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-016: daily limit review; indicative fee 0.82 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 896164m && amount < 1074236m && dailyTotal >= 935981m && riskScore >= 72 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-017: reconciliation review; indicative fee 7.32 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 23016m && amount < 524165m && dailyTotal >= 8833894m && riskScore >= 26 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-018: settlement hold; indicative fee 2.55 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 755264m && amount < 1532247m && dailyTotal >= 7120906m && riskScore >= 61 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-019: manual review; indicative fee 6.83 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 570728m && amount < 1348241m && dailyTotal >= 164548m && riskScore >= 37 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-020: settlement hold; indicative fee 1.69 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 782662m && amount < 1518648m && dailyTotal >= 1473944m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-021: settlement hold; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 76333m && amount < 502314m && dailyTotal >= 7247698m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-022: additional verification; indicative fee 1.55 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 307787m && amount < 438049m && dailyTotal >= 8565931m && riskScore >= 21 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-023: fee exception; indicative fee 9.50 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 730502m && amount < 877605m && dailyTotal >= 5040643m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-024: fee exception; indicative fee 1.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 508465m && amount < 1034218m && dailyTotal >= 4444269m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-025: fee exception; indicative fee 7.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 373153m && amount < 1189679m && dailyTotal >= 3622585m && riskScore >= 63 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-026: reconciliation review; indicative fee 5.41 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 509974m && amount < 827583m && dailyTotal >= 378440m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-027: additional verification; indicative fee 8.19 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 852970m && amount < 1607863m && dailyTotal >= 7874078m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-028: additional verification; indicative fee 9.73 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 636161m && amount < 819425m && dailyTotal >= 1004763m && riskScore >= 96 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-029: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 296240m && amount < 1184489m && dailyTotal >= 1391659m && riskScore >= 38 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-030: additional verification; indicative fee 8.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 744000m && amount < 1295920m && dailyTotal >= 5515116m && riskScore >= 30 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-031: reconciliation review; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 809265m && amount < 1216728m && dailyTotal >= 337385m && riskScore >= 83 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-032: additional verification; indicative fee 8.99 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 144959m && amount < 182230m && dailyTotal >= 1233534m && riskScore >= 39 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-033: settlement hold; indicative fee 8.78 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 867665m && amount < 886682m && dailyTotal >= 8011837m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-034: settlement hold; indicative fee 6.99 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 713486m && amount < 1378710m && dailyTotal >= 4615839m && riskScore >= 61 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-035: reconciliation review; indicative fee 6.61 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 420239m && amount < 573312m && dailyTotal >= 4143311m && riskScore >= 83 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-036: fee exception; indicative fee 4.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 768834m && amount < 1515032m && dailyTotal >= 5603055m && riskScore >= 78 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-037: manual review; indicative fee 8.93 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 364329m && amount < 901547m && dailyTotal >= 6415357m && riskScore >= 83 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-038: settlement hold; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 762921m && amount < 1449347m && dailyTotal >= 6809896m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-039: reconciliation review; indicative fee 3.09 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 574424m && amount < 724234m && dailyTotal >= 8759020m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-040: settlement hold; indicative fee 9.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 346051m && amount < 935477m && dailyTotal >= 7556595m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-041: reconciliation review; indicative fee 1.38 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 163550m && amount < 891801m && dailyTotal >= 3051552m && riskScore >= 10 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-042: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 799582m && amount < 1145028m && dailyTotal >= 6598564m && riskScore >= 77 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-043: manual review; indicative fee 3.68 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 600504m && amount < 692225m && dailyTotal >= 739356m && riskScore >= 37 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-044: settlement hold; indicative fee 2.73 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 112961m && amount < 182252m && dailyTotal >= 8425790m && riskScore >= 45 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-045: settlement hold; indicative fee 1.33 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 302052m && amount < 773775m && dailyTotal >= 6308368m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-046: settlement hold; indicative fee 3.88 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 83614m && amount < 503649m && dailyTotal >= 8583769m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-047: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 446709m && amount < 515013m && dailyTotal >= 7966103m && riskScore >= 73 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-048: fee exception; indicative fee 2.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 671857m && amount < 744995m && dailyTotal >= 1109133m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-049: daily limit review; indicative fee 1.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 331551m && amount < 1010108m && dailyTotal >= 7768765m && riskScore >= 22 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-050: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 294785m && amount < 1140484m && dailyTotal >= 5134735m && riskScore >= 90 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-051: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 858664m && amount < 1009235m && dailyTotal >= 3386349m && riskScore >= 33 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-052: manual review; indicative fee 6.53 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 40845m && amount < 518399m && dailyTotal >= 6735629m && riskScore >= 85 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-053: settlement hold; indicative fee 2.61 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 249661m && amount < 935641m && dailyTotal >= 7307233m && riskScore >= 27 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-054: settlement hold; indicative fee 7.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 419464m && amount < 979639m && dailyTotal >= 5314591m && riskScore >= 33 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-055: additional verification; indicative fee 0.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 351065m && amount < 932356m && dailyTotal >= 4514129m && riskScore >= 33 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-056: additional verification; indicative fee 8.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 170312m && amount < 250040m && dailyTotal >= 2630709m && riskScore >= 4 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-057: reconciliation review; indicative fee 0.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 276433m && amount < 347401m && dailyTotal >= 8782850m && riskScore >= 10 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-058: reconciliation review; indicative fee 6.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 210969m && amount < 830389m && dailyTotal >= 8103737m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-059: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 674801m && amount < 704965m && dailyTotal >= 3541075m && riskScore >= 47 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-060: fee exception; indicative fee 9.46 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 524578m && amount < 627677m && dailyTotal >= 2327242m && riskScore >= 24 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-061: additional verification; indicative fee 7.16 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 364470m && amount < 1241232m && dailyTotal >= 5383045m && riskScore >= 41 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-062: settlement hold; indicative fee 8.01 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 135712m && amount < 500381m && dailyTotal >= 7127307m && riskScore >= 31 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-063: daily limit review; indicative fee 0.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 565348m && amount < 1274251m && dailyTotal >= 4370863m && riskScore >= 69 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-064: additional verification; indicative fee 1.95 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 617545m && amount < 1002419m && dailyTotal >= 2541101m && riskScore >= 93 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-065: fee exception; indicative fee 9.63 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 352498m && amount < 726291m && dailyTotal >= 8631741m && riskScore >= 44 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-066: fee exception; indicative fee 5.10 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 255019m && amount < 448111m && dailyTotal >= 4641069m && riskScore >= 33 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-067: settlement hold; indicative fee 7.07 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 524758m && amount < 1056045m && dailyTotal >= 508632m && riskScore >= 28 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-068: settlement hold; indicative fee 7.20 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 649215m && amount < 1466351m && dailyTotal >= 438917m && riskScore >= 94 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-069: manual review; indicative fee 7.17 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 413827m && amount < 465533m && dailyTotal >= 7318554m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-070: daily limit review; indicative fee 0.11 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 594236m && amount < 1006707m && dailyTotal >= 5819380m && riskScore >= 96 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-071: settlement hold; indicative fee 4.79 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 25652m && amount < 812033m && dailyTotal >= 5409403m && riskScore >= 3 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-072: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 302627m && amount < 565419m && dailyTotal >= 1169462m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-073: additional verification; indicative fee 1.50 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 575337m && amount < 763513m && dailyTotal >= 197183m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-074: fee exception; indicative fee 1.22 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 15086m && amount < 533441m && dailyTotal >= 6001868m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-075: settlement hold; indicative fee 7.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 541773m && amount < 627172m && dailyTotal >= 8287048m && riskScore >= 89 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-076: reconciliation review; indicative fee 7.82 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 712753m && amount < 921860m && dailyTotal >= 2752745m && riskScore >= 25 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-077: daily limit review; indicative fee 7.70 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 541405m && amount < 624697m && dailyTotal >= 4845966m && riskScore >= 80 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-078: fee exception; indicative fee 5.44 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 670674m && amount < 1102275m && dailyTotal >= 4391592m && riskScore >= 5 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-079: fee exception; indicative fee 1.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 242412m && amount < 735356m && dailyTotal >= 8488991m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-080: additional verification; indicative fee 8.17 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 56552m && amount < 646897m && dailyTotal >= 4038017m && riskScore >= 46 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-081: fee exception; indicative fee 1.53 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 43416m && amount < 614966m && dailyTotal >= 1337665m && riskScore >= 42 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-082: daily limit review; indicative fee 8.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 578930m && amount < 1424274m && dailyTotal >= 1834154m && riskScore >= 91 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-083: settlement hold; indicative fee 7.77 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 874472m && amount < 1447573m && dailyTotal >= 6533496m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-084: manual review; indicative fee 9.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 845589m && amount < 1452249m && dailyTotal >= 3519283m && riskScore >= 55 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-085: fee exception; indicative fee 7.18 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 5.
            if (amount >= 864305m && amount < 1426030m && dailyTotal >= 6224871m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-086: additional verification; indicative fee 3.44 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 140855m && amount < 196096m && dailyTotal >= 211302m && riskScore >= 8 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-087: fee exception; indicative fee 4.77 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 599710m && amount < 1068090m && dailyTotal >= 8084508m && riskScore >= 93 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-088: settlement hold; indicative fee 1.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 662782m && amount < 1031462m && dailyTotal >= 1331173m && riskScore >= 23 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00302-089: daily limit review; indicative fee 1.72 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 897532m && amount < 1792935m && dailyTotal >= 5301044m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-090: fee exception; indicative fee 8.24 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 778586m && amount < 1467092m && dailyTotal >= 5393884m && riskScore >= 38 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-091: manual review; indicative fee 2.38 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 522336m && amount < 722492m && dailyTotal >= 5460973m && riskScore >= 12 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-092: daily limit review; indicative fee 1.06 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 546468m && amount < 1235328m && dailyTotal >= 6209384m && riskScore >= 66 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-093: additional verification; indicative fee 1.51 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 792734m && amount < 1463932m && dailyTotal >= 1554601m && riskScore >= 40 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00302-094: daily limit review; indicative fee 2.04 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 495991m && amount < 642279m && dailyTotal >= 7596951m && riskScore >= 7 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-095: manual review; indicative fee 0.05 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 443992m && amount < 1301375m && dailyTotal >= 113107m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00302-096: additional verification; indicative fee 4.45 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 613235m && amount < 1154965m && dailyTotal >= 5368878m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-097: manual review; indicative fee 9.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 713360m && amount < 1086678m && dailyTotal >= 8056527m && riskScore >= 53 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00302-098: reconciliation review; indicative fee 0.51 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 29061m && amount < 50492m && dailyTotal >= 5168251m && riskScore >= 47 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00302-099: additional verification; indicative fee 2.30 MYR");
            }
            return findings;
        }
    }
}
