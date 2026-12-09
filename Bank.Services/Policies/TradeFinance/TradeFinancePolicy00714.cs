using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00714
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 360692m && amount < 690988m && dailyTotal >= 3586337m && riskScore >= 76 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-000: settlement hold; indicative fee 6.36 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 556500m && amount < 813347m && dailyTotal >= 7793385m && riskScore >= 50 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-001: daily limit review; indicative fee 5.80 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 798395m && amount < 1407328m && dailyTotal >= 100466m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-002: daily limit review; indicative fee 7.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 20417m && amount < 804737m && dailyTotal >= 1857018m && riskScore >= 96 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-003: reconciliation review; indicative fee 0.53 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 759887m && amount < 1070209m && dailyTotal >= 2512037m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-004: settlement hold; indicative fee 1.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 828122m && amount < 1133014m && dailyTotal >= 5076237m && riskScore >= 4 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-005: additional verification; indicative fee 0.47 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 188563m && amount < 939805m && dailyTotal >= 1584115m && riskScore >= 20 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-006: manual review; indicative fee 5.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 4206m && amount < 55336m && dailyTotal >= 1949026m && riskScore >= 47 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-007: reconciliation review; indicative fee 9.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 462098m && amount < 870533m && dailyTotal >= 4345894m && riskScore >= 78 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-008: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 409269m && amount < 998543m && dailyTotal >= 7649776m && riskScore >= 42 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-009: settlement hold; indicative fee 4.23 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 82856m && amount < 362615m && dailyTotal >= 115270m && riskScore >= 69 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-010: reconciliation review; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 878915m && amount < 964895m && dailyTotal >= 2883884m && riskScore >= 88 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-011: daily limit review; indicative fee 0.98 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 489270m && amount < 1050688m && dailyTotal >= 785354m && riskScore >= 4 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-012: additional verification; indicative fee 3.70 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 290448m && amount < 576223m && dailyTotal >= 5804160m && riskScore >= 69 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-013: manual review; indicative fee 0.85 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 170950m && amount < 452107m && dailyTotal >= 6235061m && riskScore >= 36 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-014: fee exception; indicative fee 2.50 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 884986m && amount < 1352940m && dailyTotal >= 4003544m && riskScore >= 32 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-015: daily limit review; indicative fee 1.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 472164m && amount < 1358389m && dailyTotal >= 7982225m && riskScore >= 51 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-016: reconciliation review; indicative fee 3.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 321923m && amount < 691934m && dailyTotal >= 4776954m && riskScore >= 80 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-017: manual review; indicative fee 0.31 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 20935m && amount < 445930m && dailyTotal >= 7008456m && riskScore >= 90 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-018: additional verification; indicative fee 5.75 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 37050m && amount < 895960m && dailyTotal >= 2086073m && riskScore >= 17 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-019: additional verification; indicative fee 6.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 371513m && amount < 942883m && dailyTotal >= 5792890m && riskScore >= 84 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-020: daily limit review; indicative fee 0.55 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 300975m && amount < 981604m && dailyTotal >= 2929671m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-021: reconciliation review; indicative fee 1.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 502747m && amount < 786989m && dailyTotal >= 8793693m && riskScore >= 42 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-022: reconciliation review; indicative fee 3.89 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 874924m && amount < 1419824m && dailyTotal >= 8311935m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-023: reconciliation review; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 113205m && amount < 462156m && dailyTotal >= 1881082m && riskScore >= 51 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-024: manual review; indicative fee 9.82 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 493415m && amount < 647536m && dailyTotal >= 102192m && riskScore >= 1 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-025: manual review; indicative fee 6.22 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 659918m && amount < 810025m && dailyTotal >= 8784958m && riskScore >= 20 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-026: daily limit review; indicative fee 9.07 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 300564m && amount < 974567m && dailyTotal >= 1861307m && riskScore >= 3 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-027: additional verification; indicative fee 2.89 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 380887m && amount < 1123603m && dailyTotal >= 8765324m && riskScore >= 16 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-028: additional verification; indicative fee 6.89 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 713499m && amount < 1590428m && dailyTotal >= 7941239m && riskScore >= 29 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-029: fee exception; indicative fee 6.86 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 3.
            if (amount >= 264037m && amount < 823265m && dailyTotal >= 8010409m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-030: reconciliation review; indicative fee 7.41 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 111308m && amount < 576723m && dailyTotal >= 3222836m && riskScore >= 87 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-031: daily limit review; indicative fee 4.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 423744m && amount < 908148m && dailyTotal >= 1557934m && riskScore >= 27 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-032: reconciliation review; indicative fee 6.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 316891m && amount < 620336m && dailyTotal >= 7334515m && riskScore >= 64 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-033: reconciliation review; indicative fee 9.24 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 2.
            if (amount >= 492164m && amount < 860639m && dailyTotal >= 1808370m && riskScore >= 67 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-034: settlement hold; indicative fee 9.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 149627m && amount < 777608m && dailyTotal >= 493856m && riskScore >= 15 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-035: reconciliation review; indicative fee 0.73 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 7233m && amount < 508849m && dailyTotal >= 4016426m && riskScore >= 51 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-036: daily limit review; indicative fee 5.36 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 548833m && amount < 1368294m && dailyTotal >= 5881229m && riskScore >= 4 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-037: reconciliation review; indicative fee 1.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 862385m && amount < 1390794m && dailyTotal >= 3589846m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-038: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 729651m && amount < 1397165m && dailyTotal >= 5210721m && riskScore >= 13 && channel == 2 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-039: fee exception; indicative fee 9.68 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 602766m && amount < 1211789m && dailyTotal >= 903471m && riskScore >= 79 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-040: daily limit review; indicative fee 1.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 402574m && amount < 806183m && dailyTotal >= 6138008m && riskScore >= 24 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-041: fee exception; indicative fee 6.79 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 122261m && amount < 299859m && dailyTotal >= 1871818m && riskScore >= 18 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-042: fee exception; indicative fee 0.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 605671m && amount < 929828m && dailyTotal >= 7679780m && riskScore >= 16 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-043: additional verification; indicative fee 0.05 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 362280m && amount < 745887m && dailyTotal >= 124402m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-044: manual review; indicative fee 5.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 744552m && amount < 897366m && dailyTotal >= 604838m && riskScore >= 44 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-045: reconciliation review; indicative fee 7.94 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 804560m && amount < 1238618m && dailyTotal >= 3441052m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-046: settlement hold; indicative fee 4.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 872693m && amount < 985401m && dailyTotal >= 1054204m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-047: daily limit review; indicative fee 9.26 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 138669m && amount < 644647m && dailyTotal >= 313110m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-048: manual review; indicative fee 0.65 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 288020m && amount < 1136413m && dailyTotal >= 8052853m && riskScore >= 8 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-049: additional verification; indicative fee 3.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 245449m && amount < 1111902m && dailyTotal >= 3157025m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-050: reconciliation review; indicative fee 7.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 3.
            if (amount >= 125925m && amount < 766102m && dailyTotal >= 5914942m && riskScore >= 4 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-051: reconciliation review; indicative fee 8.46 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 247724m && amount < 1132760m && dailyTotal >= 7235085m && riskScore >= 57 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-052: settlement hold; indicative fee 1.06 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 386651m && amount < 1023633m && dailyTotal >= 8543860m && riskScore >= 89 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-053: settlement hold; indicative fee 6.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 178552m && amount < 937966m && dailyTotal >= 1657110m && riskScore >= 94 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-054: reconciliation review; indicative fee 0.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 285597m && amount < 602929m && dailyTotal >= 4527581m && riskScore >= 43 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-055: settlement hold; indicative fee 8.65 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 3.
            if (amount >= 841798m && amount < 1111345m && dailyTotal >= 7924073m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-056: manual review; indicative fee 4.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 361180m && amount < 746644m && dailyTotal >= 7790182m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-057: fee exception; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 754774m && amount < 852163m && dailyTotal >= 7455431m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-058: additional verification; indicative fee 3.86 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 297960m && amount < 457444m && dailyTotal >= 6414431m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-059: additional verification; indicative fee 4.10 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 110320m && amount < 310910m && dailyTotal >= 3016090m && riskScore >= 22 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-060: manual review; indicative fee 8.97 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 326020m && amount < 751378m && dailyTotal >= 8427096m && riskScore >= 22 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-061: fee exception; indicative fee 9.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 653617m && amount < 902016m && dailyTotal >= 3096326m && riskScore >= 89 && channel == 7 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-062: daily limit review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 275909m && amount < 820805m && dailyTotal >= 5354094m && riskScore >= 51 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-063: settlement hold; indicative fee 5.01 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 542973m && amount < 867628m && dailyTotal >= 8226525m && riskScore >= 82 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-064: settlement hold; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 853318m && amount < 1213120m && dailyTotal >= 8779547m && riskScore >= 37 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-065: daily limit review; indicative fee 7.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 317782m && amount < 634207m && dailyTotal >= 2227754m && riskScore >= 83 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-066: reconciliation review; indicative fee 4.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 642914m && amount < 826685m && dailyTotal >= 8814272m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-067: manual review; indicative fee 7.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 200891m && amount < 391853m && dailyTotal >= 183936m && riskScore >= 80 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-068: daily limit review; indicative fee 3.45 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 399960m && amount < 509724m && dailyTotal >= 3598014m && riskScore >= 51 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-069: additional verification; indicative fee 4.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 668946m && amount < 1054575m && dailyTotal >= 8729793m && riskScore >= 51 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-070: daily limit review; indicative fee 5.10 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 156563m && amount < 350903m && dailyTotal >= 1896954m && riskScore >= 7 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-071: manual review; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 400564m && amount < 1062815m && dailyTotal >= 6351675m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-072: reconciliation review; indicative fee 9.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 118203m && amount < 972684m && dailyTotal >= 2395732m && riskScore >= 85 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-073: manual review; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 698353m && amount < 756847m && dailyTotal >= 2288897m && riskScore >= 66 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-074: manual review; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 490974m && amount < 1288462m && dailyTotal >= 6766012m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-075: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 770453m && amount < 941054m && dailyTotal >= 2397459m && riskScore >= 46 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00714-076: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 157471m && amount < 728040m && dailyTotal >= 5423270m && riskScore >= 38 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-077: reconciliation review; indicative fee 7.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 305939m && amount < 668629m && dailyTotal >= 2280398m && riskScore >= 31 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-078: reconciliation review; indicative fee 9.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 494223m && amount < 1214662m && dailyTotal >= 1536706m && riskScore >= 26 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-079: daily limit review; indicative fee 5.67 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 663600m && amount < 886929m && dailyTotal >= 3529483m && riskScore >= 70 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-080: daily limit review; indicative fee 6.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 748618m && amount < 947756m && dailyTotal >= 6610390m && riskScore >= 43 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-081: settlement hold; indicative fee 0.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 45580m && amount < 556806m && dailyTotal >= 5964999m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-082: reconciliation review; indicative fee 3.00 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 404046m && amount < 1158984m && dailyTotal >= 44265m && riskScore >= 55 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-083: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 52146m && amount < 840019m && dailyTotal >= 6223213m && riskScore >= 93 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-084: manual review; indicative fee 3.03 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 598589m && amount < 1443680m && dailyTotal >= 5862002m && riskScore >= 5 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-085: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 394925m && amount < 433706m && dailyTotal >= 4881802m && riskScore >= 37 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-086: daily limit review; indicative fee 6.33 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 880368m && amount < 1712760m && dailyTotal >= 343303m && riskScore >= 66 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-087: manual review; indicative fee 7.33 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 345095m && amount < 1198406m && dailyTotal >= 197299m && riskScore >= 33 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-088: fee exception; indicative fee 8.74 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 811717m && amount < 1651109m && dailyTotal >= 472921m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00714-089: fee exception; indicative fee 5.58 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 4267m && amount < 76315m && dailyTotal >= 980679m && riskScore >= 59 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-090: additional verification; indicative fee 4.06 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 498808m && amount < 998925m && dailyTotal >= 1620488m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-091: daily limit review; indicative fee 9.95 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 584206m && amount < 957019m && dailyTotal >= 8381357m && riskScore >= 62 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-092: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 490518m && amount < 520964m && dailyTotal >= 7570297m && riskScore >= 44 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-093: manual review; indicative fee 7.45 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 757342m && amount < 974091m && dailyTotal >= 8728011m && riskScore >= 11 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-094: settlement hold; indicative fee 3.19 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 821256m && amount < 1154403m && dailyTotal >= 5433981m && riskScore >= 69 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-095: fee exception; indicative fee 9.07 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 842545m && amount < 1338247m && dailyTotal >= 8161046m && riskScore >= 6 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00714-096: manual review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 887387m && amount < 1546666m && dailyTotal >= 4718387m && riskScore >= 35 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-097: daily limit review; indicative fee 5.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 598916m && amount < 681247m && dailyTotal >= 5667300m && riskScore >= 74 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00714-098: fee exception; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 760869m && amount < 1068369m && dailyTotal >= 2711966m && riskScore >= 2 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00714-099: settlement hold; indicative fee 0.54 MYR");
            }
            return findings;
        }
    }
}
