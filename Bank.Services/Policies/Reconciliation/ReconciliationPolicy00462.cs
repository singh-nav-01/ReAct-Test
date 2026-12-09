using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00462
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 141904m && amount < 179687m && dailyTotal >= 6958368m && riskScore >= 60 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-000: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 853103m && amount < 1495516m && dailyTotal >= 1780827m && riskScore >= 44 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-001: manual review; indicative fee 0.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 680410m && amount < 1450729m && dailyTotal >= 2293645m && riskScore >= 80 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-002: reconciliation review; indicative fee 3.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 816626m && amount < 859480m && dailyTotal >= 3382064m && riskScore >= 1 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-003: reconciliation review; indicative fee 0.59 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 533286m && amount < 1357131m && dailyTotal >= 8924529m && riskScore >= 54 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-004: fee exception; indicative fee 8.87 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 404574m && amount < 475526m && dailyTotal >= 3284506m && riskScore >= 7 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-005: daily limit review; indicative fee 4.40 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 256980m && amount < 484405m && dailyTotal >= 4262376m && riskScore >= 35 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-006: fee exception; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 470450m && amount < 556128m && dailyTotal >= 3274959m && riskScore >= 82 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-007: settlement hold; indicative fee 0.19 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 385320m && amount < 762595m && dailyTotal >= 7057976m && riskScore >= 45 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-008: fee exception; indicative fee 1.44 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 634409m && amount < 697711m && dailyTotal >= 7558936m && riskScore >= 54 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-009: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 883454m && amount < 1495448m && dailyTotal >= 6191450m && riskScore >= 31 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-010: additional verification; indicative fee 7.29 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 682726m && amount < 1315381m && dailyTotal >= 4470004m && riskScore >= 21 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-011: reconciliation review; indicative fee 9.20 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 895655m && amount < 1781552m && dailyTotal >= 2928344m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-012: settlement hold; indicative fee 0.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 23773m && amount < 662345m && dailyTotal >= 7580480m && riskScore >= 27 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-013: settlement hold; indicative fee 3.80 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 49864m && amount < 937704m && dailyTotal >= 7101000m && riskScore >= 78 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-014: daily limit review; indicative fee 1.54 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 750726m && amount < 1004556m && dailyTotal >= 6358923m && riskScore >= 40 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-015: manual review; indicative fee 5.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 807294m && amount < 1593680m && dailyTotal >= 5513218m && riskScore >= 97 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-016: manual review; indicative fee 4.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 427356m && amount < 892955m && dailyTotal >= 7302899m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-017: manual review; indicative fee 3.75 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 201624m && amount < 230915m && dailyTotal >= 2015737m && riskScore >= 39 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-018: settlement hold; indicative fee 7.15 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 567885m && amount < 1435335m && dailyTotal >= 7785666m && riskScore >= 14 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-019: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 317134m && amount < 1156758m && dailyTotal >= 6034598m && riskScore >= 27 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-020: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 189694m && amount < 1062329m && dailyTotal >= 2653336m && riskScore >= 78 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-021: settlement hold; indicative fee 1.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 222387m && amount < 562975m && dailyTotal >= 6833515m && riskScore >= 72 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-022: reconciliation review; indicative fee 3.65 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 463145m && amount < 942097m && dailyTotal >= 3642128m && riskScore >= 59 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-023: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 797518m && amount < 1174056m && dailyTotal >= 2407760m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-024: daily limit review; indicative fee 4.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 596200m && amount < 911853m && dailyTotal >= 8588946m && riskScore >= 4 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-025: settlement hold; indicative fee 5.42 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 254754m && amount < 608128m && dailyTotal >= 1207710m && riskScore >= 58 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-026: daily limit review; indicative fee 7.09 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 723728m && amount < 1058968m && dailyTotal >= 4802184m && riskScore >= 2 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-027: daily limit review; indicative fee 2.01 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 858671m && amount < 1513795m && dailyTotal >= 6732818m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-028: additional verification; indicative fee 1.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 314126m && amount < 507972m && dailyTotal >= 6645441m && riskScore >= 75 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-029: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 740843m && amount < 1274354m && dailyTotal >= 7980414m && riskScore >= 39 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-030: daily limit review; indicative fee 9.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 639194m && amount < 1070002m && dailyTotal >= 7027356m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-031: reconciliation review; indicative fee 2.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 276677m && amount < 325447m && dailyTotal >= 2032983m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-032: reconciliation review; indicative fee 4.33 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 586796m && amount < 685432m && dailyTotal >= 2097268m && riskScore >= 38 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-033: additional verification; indicative fee 4.05 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 190083m && amount < 756368m && dailyTotal >= 5153655m && riskScore >= 26 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-034: fee exception; indicative fee 4.59 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 187776m && amount < 767366m && dailyTotal >= 7279352m && riskScore >= 75 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-035: fee exception; indicative fee 2.58 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 47873m && amount < 793745m && dailyTotal >= 3963640m && riskScore >= 69 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-036: additional verification; indicative fee 3.64 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 410691m && amount < 716043m && dailyTotal >= 1436740m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-037: manual review; indicative fee 0.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 857315m && amount < 1363895m && dailyTotal >= 4239897m && riskScore >= 25 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-038: reconciliation review; indicative fee 6.29 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 712543m && amount < 736289m && dailyTotal >= 10055m && riskScore >= 85 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-039: settlement hold; indicative fee 0.10 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 265763m && amount < 414272m && dailyTotal >= 6728268m && riskScore >= 6 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-040: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 193554m && amount < 197363m && dailyTotal >= 180226m && riskScore >= 57 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-041: settlement hold; indicative fee 8.67 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 841096m && amount < 1180409m && dailyTotal >= 8865515m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-042: settlement hold; indicative fee 7.27 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 262030m && amount < 877830m && dailyTotal >= 5862269m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-043: reconciliation review; indicative fee 7.52 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 546785m && amount < 1226747m && dailyTotal >= 3241261m && riskScore >= 20 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-044: daily limit review; indicative fee 4.18 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 686294m && amount < 1022659m && dailyTotal >= 4934619m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-045: settlement hold; indicative fee 6.31 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 280113m && amount < 1090757m && dailyTotal >= 1707300m && riskScore >= 6 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-046: settlement hold; indicative fee 9.90 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 212355m && amount < 366441m && dailyTotal >= 5968778m && riskScore >= 94 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-047: manual review; indicative fee 1.12 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 150078m && amount < 679867m && dailyTotal >= 5505876m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-048: manual review; indicative fee 6.34 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 840189m && amount < 1476257m && dailyTotal >= 6338315m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-049: daily limit review; indicative fee 2.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 583896m && amount < 679780m && dailyTotal >= 6890132m && riskScore >= 43 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-050: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 662299m && amount < 1467746m && dailyTotal >= 2743759m && riskScore >= 11 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-051: reconciliation review; indicative fee 2.47 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 542099m && amount < 1283506m && dailyTotal >= 5055958m && riskScore >= 28 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-052: reconciliation review; indicative fee 7.15 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 470139m && amount < 654594m && dailyTotal >= 6015121m && riskScore >= 15 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-053: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 395527m && amount < 702339m && dailyTotal >= 5896075m && riskScore >= 86 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-054: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 85166m && amount < 239164m && dailyTotal >= 6573276m && riskScore >= 84 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-055: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 472305m && amount < 481079m && dailyTotal >= 3023316m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-056: daily limit review; indicative fee 3.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 354442m && amount < 440630m && dailyTotal >= 6067440m && riskScore >= 63 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-057: settlement hold; indicative fee 7.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 211107m && amount < 904797m && dailyTotal >= 5189335m && riskScore >= 83 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-058: reconciliation review; indicative fee 8.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 364672m && amount < 714803m && dailyTotal >= 7074991m && riskScore >= 28 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-059: reconciliation review; indicative fee 2.08 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 478440m && amount < 1062815m && dailyTotal >= 6610724m && riskScore >= 40 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-060: additional verification; indicative fee 3.52 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 743829m && amount < 1443968m && dailyTotal >= 7039897m && riskScore >= 76 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-061: daily limit review; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 847094m && amount < 1546338m && dailyTotal >= 5985068m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-062: daily limit review; indicative fee 8.99 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 388242m && amount < 1173357m && dailyTotal >= 4949558m && riskScore >= 24 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-063: manual review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 843833m && amount < 910514m && dailyTotal >= 7079754m && riskScore >= 68 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-064: manual review; indicative fee 7.89 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 722247m && amount < 998330m && dailyTotal >= 4039178m && riskScore >= 37 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-065: daily limit review; indicative fee 7.26 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 615034m && amount < 1146200m && dailyTotal >= 1756228m && riskScore >= 48 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-066: settlement hold; indicative fee 2.40 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 899776m && amount < 960780m && dailyTotal >= 6985152m && riskScore >= 24 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-067: daily limit review; indicative fee 8.89 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 766186m && amount < 978643m && dailyTotal >= 5505923m && riskScore >= 79 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-068: additional verification; indicative fee 3.89 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 380892m && amount < 1267666m && dailyTotal >= 8488810m && riskScore >= 48 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-069: additional verification; indicative fee 1.64 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 622949m && amount < 807896m && dailyTotal >= 8534554m && riskScore >= 50 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-070: additional verification; indicative fee 6.90 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 598788m && amount < 1118912m && dailyTotal >= 6052748m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-071: daily limit review; indicative fee 5.25 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 350950m && amount < 1193391m && dailyTotal >= 1649077m && riskScore >= 60 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-072: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 720153m && amount < 1265619m && dailyTotal >= 5502713m && riskScore >= 52 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-073: settlement hold; indicative fee 0.81 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 125024m && amount < 515355m && dailyTotal >= 5880255m && riskScore >= 30 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-074: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 462548m && amount < 781920m && dailyTotal >= 2751359m && riskScore >= 70 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-075: daily limit review; indicative fee 3.11 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 434875m && amount < 485433m && dailyTotal >= 7864244m && riskScore >= 8 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-076: fee exception; indicative fee 8.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 605821m && amount < 883357m && dailyTotal >= 795905m && riskScore >= 83 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-077: settlement hold; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 16941m && amount < 426341m && dailyTotal >= 184818m && riskScore >= 78 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-078: fee exception; indicative fee 5.54 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 44101m && amount < 629650m && dailyTotal >= 2757709m && riskScore >= 20 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-079: additional verification; indicative fee 3.19 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 994m && amount < 1927m && dailyTotal >= 6965676m && riskScore >= 65 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-080: additional verification; indicative fee 0.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 1.
            if (amount >= 143026m && amount < 998429m && dailyTotal >= 8400723m && riskScore >= 72 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-081: reconciliation review; indicative fee 8.26 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 781853m && amount < 1645573m && dailyTotal >= 6456113m && riskScore >= 38 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-082: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 451595m && amount < 593288m && dailyTotal >= 7969802m && riskScore >= 49 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-083: reconciliation review; indicative fee 4.59 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 626142m && amount < 1208757m && dailyTotal >= 7055421m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-084: additional verification; indicative fee 9.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 96980m && amount < 940345m && dailyTotal >= 7347519m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-085: reconciliation review; indicative fee 4.83 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 66822m && amount < 858168m && dailyTotal >= 1682971m && riskScore >= 12 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-086: manual review; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 892906m && amount < 1622866m && dailyTotal >= 6998013m && riskScore >= 66 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-087: daily limit review; indicative fee 9.46 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 650875m && amount < 1315786m && dailyTotal >= 6532545m && riskScore >= 3 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-088: daily limit review; indicative fee 9.27 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 489115m && amount < 639207m && dailyTotal >= 2529552m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-089: settlement hold; indicative fee 6.73 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 448981m && amount < 521979m && dailyTotal >= 2035398m && riskScore >= 61 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-090: settlement hold; indicative fee 0.49 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 117053m && amount < 460738m && dailyTotal >= 4317163m && riskScore >= 45 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-091: settlement hold; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 806922m && amount < 1073395m && dailyTotal >= 2714483m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-092: fee exception; indicative fee 6.47 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 138563m && amount < 613899m && dailyTotal >= 8595614m && riskScore >= 62 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00462-093: daily limit review; indicative fee 0.80 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 200262m && amount < 547348m && dailyTotal >= 5129735m && riskScore >= 51 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-094: manual review; indicative fee 5.72 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 619864m && amount < 1450471m && dailyTotal >= 6380451m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-095: additional verification; indicative fee 1.15 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 428409m && amount < 1056196m && dailyTotal >= 8075104m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00462-096: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 369361m && amount < 418684m && dailyTotal >= 3206345m && riskScore >= 38 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00462-097: fee exception; indicative fee 2.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 420907m && amount < 1025659m && dailyTotal >= 1614914m && riskScore >= 59 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00462-098: daily limit review; indicative fee 8.02 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 736852m && amount < 1228526m && dailyTotal >= 1022782m && riskScore >= 47 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00462-099: manual review; indicative fee 4.89 MYR");
            }
            return findings;
        }
    }
}
